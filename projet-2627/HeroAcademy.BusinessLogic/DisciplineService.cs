using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

/// <summary>F2 : les règles des disciplines (filtre, contraintes des champs, R8, R9).</summary>
public class DisciplineService
{
    private readonly DataStore _store;

    /// <summary>Reçoit le DataStore partagé par tous les services.</summary>
    public DisciplineService(DataStore store)
    {
        _store = store;
    }

    /// <summary>Toutes les disciplines.</summary>
    public List<Discipline> GetAll()
    {
        return _store.Disciplines.GetAll();
    }

    /// <summary>Seulement les disciplines qui demandent ce type de lieu (filtre « Required venue »).</summary>
    public List<Discipline> GetAll(VenueType requiredVenue)
    {
        var result = new List<Discipline>();
        foreach (var discipline in GetAll())
        {
            if (discipline.RequiredVenue == requiredVenue)
                result.Add(discipline);
        }
        return result;
    }

    /// <summary>Vérifie la discipline, puis l'ajoute.</summary>
    public void Add(Discipline discipline)
    {
        Check(discipline);
        _store.Disciplines.Add(discipline);
    }

    /// <summary>Vérifie la discipline, puis remplace l'ancienne version.</summary>
    public void Update(Discipline discipline)
    {
        Check(discipline);
        _store.Disciplines.Update(discipline);
    }

    /// <summary>R9 : une discipline utilisée par un entraînement, MÊME ANNULÉ, ne peut pas être supprimée.</summary>
    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.DisciplineId == id)
                throw new BusinessRuleException("R9: This discipline cannot be deleted: it is still part of a training session (even cancelled).");
        }

        _store.Disciplines.Delete(id);
    }

    /// <summary>Heures déjà planifiées pour cette discipline (entraînements planifiés seulement).</summary>
    public decimal PlannedHours(int disciplineId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.DisciplineId == disciplineId && !training.IsCancelled)
                total += training.DurationHours;
        }
        return total;
    }

    /// <summary>Rassemble TOUTES les erreurs, puis lève UNE seule exception.</summary>
    private void Check(Discipline discipline)
    {
        discipline.Name = (discipline.Name ?? "").Trim();
        var errors = new List<string>();

        if (discipline.Name == "")
            errors.Add("The name is required.");

        // R8 : nom unique, majuscules ignorées, sans se comparer à soi-même
        foreach (var other in GetAll())
        {
            if (other.Id != discipline.Id && other.Name.ToLower() == discipline.Name.ToLower())
                errors.Add("R8: There is already a discipline called “" + discipline.Name + "”.");
        }

        if (discipline.Apprentices < 1)
            errors.Add("A discipline needs at least 1 apprentice.");

        // Multiple de 0,5 : le pas des créneaux (30 min) converti en heures. Le "m" garde la décimale.
        var stepHours = Timetable.StepMinutes / 60m;
        if (discipline.HoursPerWeek <= 0 || discipline.HoursPerWeek % stepHours != 0)
            errors.Add("The hours per week must be greater than 0, in steps of 0.5 h (e.g. 0.5, 1, 1.5).");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}
