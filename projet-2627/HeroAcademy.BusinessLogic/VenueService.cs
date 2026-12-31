using HeroAcademy.DataAccess;
using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

/// <summary>F3 : les règles des lieux (filtre, occupation, contraintes des champs, R8, R9).</summary>
public class VenueService
{
    private readonly DataStore _store;

    /// <summary>Reçoit le DataStore partagé par tous les services.</summary>
    public VenueService(DataStore store)
    {
        _store = store;
    }

    /// <summary>Tous les lieux.</summary>
    public List<Venue> GetAll()
    {
        return _store.Venues.GetAll();
    }

    /// <summary>Seulement les lieux de ce type (filtre « Type »).</summary>
    public List<Venue> GetAll(VenueType type)
    {
        var list = new List<Venue>();
        foreach (var venue in GetAll())
        {
            if (venue.Type == type)
                list.Add(venue);
        }
        return list;
    }

    /// <summary>Vérifie le lieu, puis l'ajoute.</summary>
    public void Add(Venue venue)
    {
        Check(venue);
        _store.Venues.Add(venue);
    }

    /// <summary>Vérifie le lieu, puis remplace l'ancienne version.</summary>
    public void Update(Venue venue)
    {
        Check(venue);
        _store.Venues.Update(venue);
    }

    /// <summary>R9 : un lieu utilisé par un entraînement, MÊME ANNULÉ, ne peut pas être supprimé.</summary>
    public void Delete(int id)
    {
        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.VenueId == id)
                throw new BusinessRuleException("R9: This venue cannot be deleted: it is still part of a training session (even cancelled).");
        }

        _store.Venues.Delete(id);
    }

    /// <summary>Heures réservées dans ce lieu cette semaine (entraînements planifiés seulement), sur les 50 h d'ouverture.</summary>
    public decimal BookedHours(int venueId)
    {
        decimal total = 0;

        foreach (var training in _store.Trainings.GetAll())
        {
            if (training.VenueId == venueId && !training.IsCancelled)
                total += training.DurationHours;
        }
        return total;
    }

    /// <summary>Rassemble TOUTES les erreurs, puis lève UNE seule exception.</summary>
    private void Check(Venue venue)
    {
        venue.Name = (venue.Name ?? "").Trim();
        var errors = new List<string>();

        if (venue.Name == "")
            errors.Add("The name is required.");

        // R8 : nom unique, majuscules ignorées, sans se comparer à soi-même
        foreach (var other in GetAll())
        {
            if (other.Id != venue.Id && other.Name.ToLower() == venue.Name.ToLower())
                errors.Add("R8: There is already a venue called “" + venue.Name + "”.");
        }

        if (venue.Capacity < 1)
            errors.Add("A venue needs at least 1 seat.");

        if (errors.Count > 0)
            throw new BusinessRuleException(errors);
    }
}
