using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

/// <summary>
/// F1 : les règles des mentors (contraintes des champs, R8, R9).
/// Les fenêtres passent TOUJOURS par ce service, jamais directement par le dépôt.
/// </summary>
public class MentorService
{
    public const int MinLevel = 1;
    public const int MaxLevel = 99;
    public const decimal MinEndurance = 1;
    public const decimal MaxEndurance = 30;

    private readonly DataStore _store;

    /// <summary>Reçoit le DataStore partagé par tous les services.</summary>
    public MentorService(DataStore store)
    {
        _store = store;
    }

    /// <summary>
    /// Les mentors dont le nom ou le surnom contient le texte (majuscules ignorées).
    /// Recherche vide : tous les mentors (car "Aldric".Contains("") vaut toujours vrai).
    /// </summary>
    public List<Mentor> GetAll(string search)
    {
        search = (search ?? "").Trim().ToLower();
        var result = new List<Mentor>();

        foreach (var mentor in _store.Mentors.GetAll())
        {
            var name = mentor.Name.ToLower();
            var nickName = (mentor.NickName ?? "").ToLower();   // le surnom est facultatif

            if (name.Contains(search) || nickName.Contains(search))
                result.Add(mentor);
        }
        return result;
    }

    /// <summary>Vérifie le mentor, puis l'ajoute (le dépôt lui donne son identifiant).</summary>
    public void Add(Mentor mentor)
    {
        Check(mentor);
        _store.Mentors.Add(mentor);
    }

    /// <summary>Vérifie le mentor, puis remplace l'ancienne version.</summary>
    public void Update(Mentor mentor)
    {
        Check(mentor);
        _store.Mentors.Update(mentor);
    }

    /// <summary>R9 : un mentor utilisé par un entraînement, MÊME ANNULÉ, ne peut pas être supprimé.</summary>
    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.MentorId == id)
                throw new BusinessRuleException("R9: This mentor cannot be deleted: he is still part of a training session (even cancelled).");
        }

        _store.Mentors.Delete(id);
    }

    /// <summary>
    /// Heures déjà planifiées pour ce mentor (entraînements planifiés seulement).
    /// Recalculé à chaque appel : une annulation est donc prise en compte tout de suite.
    /// </summary>
    public decimal PlannedHours(int mentorId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.MentorId == mentorId && !training.IsCancelled)
                total += training.DurationHours;
        }
        return total;
    }

    /// <summary>Rassemble TOUTES les erreurs, puis lève UNE seule exception.</summary>
    private void Check(Mentor mentor)
    {
        mentor.Name = (mentor.Name ?? "").Trim();
        mentor.NickName = (mentor.NickName ?? "").Trim();
        var errors = new List<string>();

        if (mentor.Name == "")
            errors.Add("The name is required.");

        // R8 : aucun AUTRE mentor ne porte ce nom ("aldric" = "Aldric").
        // other.Id != mentor.Id : en modification, le mentor n'est pas comparé à lui-même.
        foreach (var other in _store.Mentors.GetAll())
        {
            if (other.Id != mentor.Id && other.Name.ToLower() == mentor.Name.ToLower())
                errors.Add("R8: There is already a mentor called “" + mentor.Name + "”.");
        }

        if (mentor.Level < MinLevel || mentor.Level > MaxLevel)
            errors.Add("The level must be between " + MinLevel + " and " + MaxLevel + ".");

        if (mentor.MaxEndurance < MinEndurance || mentor.MaxEndurance > MaxEndurance)
            errors.Add("The endurance must be between " + MinEndurance + " and " + MaxEndurance + " hours.");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}
