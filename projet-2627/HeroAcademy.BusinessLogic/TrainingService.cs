using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

/// <summary>
/// F4 : les entraînements. C'est le cœur du projet : R1 à R7 (méthode Check) et R10 (cycle de vie).
/// </summary>
public class TrainingService
{
    private readonly DataStore _store;

    /// <summary>Reçoit le DataStore partagé par tous les services.</summary>
    public TrainingService(DataStore store)
    {
        _store = store;
    }

    /// <summary>
    /// Les entraînements avec les noms (grille de F4, calendrier de F5, export de F7),
    /// triés par jour puis par heure de début. includeCancelled : inclure aussi les annulés.
    /// </summary>
    public List<TrainingView> GetAll(bool includeCancelled)
    {
        // Chaque fichier est lu UNE fois, pas une fois par entraînement
        var disciplines = _store.Disciplines.GetAll();
        var mentors = _store.Mentors.GetAll();
        var venues = _store.Venues.GetAll();
        var views = new List<TrainingView>();

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.IsCancelled && !includeCancelled)
                continue;

            // On cherche les trois noms correspondant aux identifiants
            var view = new TrainingView { Training = training };
            foreach (var discipline in disciplines)
            {
                if (discipline.Id == training.DisciplineId)
                {
                    view.DisciplineName = discipline.Name;
                    view.HeroClass = discipline.HeroClass;
                }
            }

            foreach (var mentor in mentors)
            {
                if (mentor.Id == training.MentorId)
                    view.MentorName = mentor.Name;
            }

            foreach (var venue in venues)
            {
                if (venue.Id == training.VenueId)
                    view.VenueName = venue.Name;
            }

            // Tri par insertion (sans LINQ) : on avance tant que l'élément de la liste vient avant,
            // puis on insère à cet endroit. La liste reste toujours triée.
            var position = 0;
            while (position < views.Count && ComesBefore(views[position].Training, training))
                position++;
            views.Insert(position, view);
        }
        return views;
    }

    /// <summary>Vrai si a vient avant b : d'abord le jour, puis l'heure de début.</summary>
    private static bool ComesBefore(Training a, Training b)
    {
        if (a.WeekDay != b.WeekDay)
            return a.WeekDay < b.WeekDay;   // les énumérations se comparent dans leur ordre : Monday < Tuesday
        return a.StartTime <= b.StartTime;
    }

    /// <summary>Planifie un nouvel entraînement (statut Planned), après avoir vérifié R1 à R7.</summary>
    public void Schedule(Training elem)
    {
        elem.Status = TrainingStatus.Planned;
        elem.CancellationReason = "";
        Check(elem);
        _store.Trainings.Add(elem);
    }

    /// <summary>
    /// Modifie un entraînement (même identifiant). Le statut et le motif sont conservés.
    /// R10 : un entraînement annulé ne peut pas être modifié (on le vérifie AVANT les autres règles).
    /// </summary>
    public void Update(Training elem)
    {
        var existing = Find(elem.Id);
        if (existing.IsCancelled)
            throw new BusinessRuleException("R10: A cancelled training session cannot be modified. Reactivate it first.");

        elem.Status = existing.Status;
        elem.CancellationReason = existing.CancellationReason;
        Check(elem);
        _store.Trainings.Update(elem);
    }

    /// <summary>R10 : on n'annule qu'un entraînement planifié, et un motif est obligatoire.</summary>
    public void Cancel(int id, string reason)
    {
        var elem = Find(id);
        reason = (reason ?? "").Trim();

        if (elem.IsCancelled)
            throw new BusinessRuleException("R10: This training session is already cancelled.");
        if (reason == "")
            throw new BusinessRuleException("R10: A reason is required to cancel a training session.");

        elem.Status = TrainingStatus.Cancelled;
        elem.CancellationReason = reason;
        _store.Trainings.Update(elem);
    }

    /// <summary>
    /// R10 : on ne réactive qu'un entraînement annulé. TOUTES les règles sont revérifiées :
    /// pendant qu'il était annulé, le lieu ou le mentor a pu être repris.
    /// </summary>
    public void Reactivate(int id)
    {
        var elem = Find(id);
        if (!elem.IsCancelled)
            throw new BusinessRuleException("R10: Only a cancelled training session can be reactivated.");

        elem.Status = TrainingStatus.Planned;
        elem.CancellationReason = "";
        Check(elem);
        _store.Trainings.Update(elem);
    }

    /// <summary>R10 : seul un entraînement annulé peut être supprimé.</summary>
    public void Delete(int id)
    {
        var elem = Find(id);
        if (!elem.IsCancelled)
            throw new BusinessRuleException("R10: Only a cancelled training session can be deleted. Cancel it first.");

        _store.Trainings.Delete(elem.Id);
    }

    /// <summary>L'entraînement qui a cet identifiant, ou une BusinessRuleException s'il n'existe plus.</summary>
    private Training Find(int id)
    {
        var elem = _store.Trainings.GetById(id);
        if (elem == null)
            throw new BusinessRuleException("This training session no longer exists.");
        return elem;
    }

    /// <summary>
    /// Vérifie R1 à R7. Rassemble toutes les erreurs dans une liste, puis lève UNE BusinessRuleException
    /// dont le message contient une erreur par ligne, chacune précédée du numéro de la règle.
    /// </summary>
    private void Check(Training elem)
    {
        var errors = new List<string>();

        // Arrêt immédiat : sans la discipline, le mentor et le lieu, R2 à R7 n'ont pas de sens
        var mentor = _store.Mentors.GetById(elem.MentorId);
        var venue = _store.Venues.GetById(elem.VenueId);
        var discipline = _store.Disciplines.GetById(elem.DisciplineId);

        if (mentor == null)
            errors.Add("The mentor does not exist.");
        if (venue == null)
            errors.Add("The venue does not exist.");
        if (discipline == null)
            errors.Add("The discipline does not exist.");
        if (errors.Count > 0)
            throw new BusinessRuleException(errors);

        // R1 : entre 08:00 et 18:00, sur des demi-heures, le début avant la fin
        var r1Ok = true;
        if (elem.StartTime >= elem.EndTime)
        {
            errors.Add("R1: The start of the training session must be before its end.");
            r1Ok = false;
        }
        if (elem.StartTime < Timetable.Opening || elem.EndTime > Timetable.Closing)
        {
            errors.Add("R1: A training session must take place between " + Timetable.Opening.ToString("HH:mm")
                       + " and " + Timetable.Closing.ToString("HH:mm") + ".");
            r1Ok = false;
        }
        if (!Timetable.IsOnStep(elem.StartTime) || !Timetable.IsOnStep(elem.EndTime))
        {
            errors.Add("R1: The hours must be on a half hour (e.g. 08:00, 08:30, 09:00).");
            r1Ok = false;
        }

        // R4 : assez de places dans le lieu
        if (venue.Capacity < discipline.Apprentices)
            errors.Add("R4: " + venue.Name + " (" + venue.Capacity + " seats) is too small for "
                       + discipline.Apprentices + " apprentices.");

        // R5 : le type de lieu demandé par la discipline
        if (venue.Type != discipline.RequiredVenue)
            errors.Add("R5: " + discipline.Name + " needs a venue of type " + DisplayNames.Of(discipline.RequiredVenue)
                       + ", but " + venue.Name + " is of type " + DisplayNames.Of(venue.Type) + ".");

        // R2, R3, R6, R7 utilisent les heures : sans un R1 correct elles n'ont pas de sens
        // (DurationHours est faux quand la fin est avant le début)
        if (r1Ok)
        {
            decimal mentorHours = 0;
            decimal disciplineHours = 0;

            // On parcourt les autres entraînements UNE seule fois pour R2, R3, R6 et R7
            foreach (var other in _store.Trainings.GetAll())
            {
                if (other.Id == elem.Id)
                    continue;   // en modification : on ne se compare jamais à son ancienne version
                if (other.IsCancelled)
                    continue;   // R10 : les entraînements annulés ne comptent pas

                var sameSlot = other.WeekDay == elem.WeekDay
                               && Timetable.Overlap(elem.StartTime, elem.EndTime, other.StartTime, other.EndTime);
                var slotText = DisplayNames.Of(other.WeekDay) + " from " + other.StartTime.ToString("HH:mm")
                               + " to " + other.EndTime.ToString("HH:mm");

                // R2 : le lieu est libre
                if (sameSlot && other.VenueId == elem.VenueId)
                    errors.Add("R2: " + venue.Name + " is already taken on " + slotText + ".");

                // R3 : le mentor n'est pas déjà ailleurs
                if (sameSlot && other.MentorId == elem.MentorId)
                    errors.Add("R3: " + mentor.Name + " is already training on " + slotText + ".");

                // On additionne les heures déjà planifiées du mentor (R6) et de la discipline (R7)
                if (other.MentorId == elem.MentorId)
                    mentorHours += other.DurationHours;
                if (other.DisciplineId == elem.DisciplineId)
                    disciplineHours += other.DurationHours;
            }

            // R6 : l'endurance du mentor (atteindre la limite pile est PERMIS, d'où le ">")
            mentorHours += elem.DurationHours;
            if (mentorHours > mentor.MaxEndurance)
                errors.Add("R6: " + mentor.Name + " would be exhausted: " + mentorHours
                           + " h of training for an endurance of " + mentor.MaxEndurance + " h.");

            // R7 : les heures par semaine de la discipline
            disciplineHours += elem.DurationHours;
            if (disciplineHours > discipline.HoursPerWeek)
                errors.Add("R7: " + discipline.Name + " would have " + disciplineHours
                           + " h per week instead of " + discipline.HoursPerWeek + " h.");
        }

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}
