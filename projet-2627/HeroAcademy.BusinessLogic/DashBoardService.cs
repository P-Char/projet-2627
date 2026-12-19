using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

/// <summary>F6 - Le tableau de la guilde : jauges, disciplines incomplètes, hauts faits, prestige.</summary>
public class DashBoardService
{
    public const int PointsPerHour = 10;
    public const int PointsPerAchievement = 250;
    public const int FlourishingTarget = 25;     // au moins 25 entraînements planifiés
    public const decimal RestedLimit = 0.80m;    // aucun mentor au-dessus de 80 % de son endurance

    private readonly DataStore _store;

    public DashBoardService(DataStore store)
    {
        _store = store;
    }

    /// <summary>Une jauge par mentor : heures planifiées sur son endurance.</summary>
    public List<Measure> MentorEndurance()
    {
        var mentorService = new MentorService(_store);
        var result = new List<Measure>();
        foreach (var mentor in _store.Mentors.GetAll())
        {
            result.Add(new Measure
            {
                Name = mentor.Name,
                Value = mentorService.PlannedHours(mentor.Id),
                Maximum = mentor.MaxEndurance
            });
        }
        return result;
    }

    /// <summary>Une jauge par lieu : heures réservées sur les 50 h d'ouverture.</summary>
    public List<Measure> VenueOccupancy()
    {
        var venueService = new VenueService(_store);
        var result = new List<Measure>();
        foreach (var venue in _store.Venues.GetAll())
        {
            result.Add(new Measure
            {
                Name = venue.Name,
                Value = venueService.BookedHours(venue.Id),
                Maximum = Timetable.OpeningHoursPerWeek
            });
        }
        return result;
    }

    /// <summary>Les disciplines qui n'ont pas encore toutes leurs heures planifiées.</summary>
    public List<Measure> IncompleteDisciplines()
    {
        var disciplineService = new DisciplineService(_store);
        var result = new List<Measure>();
        foreach (var discipline in _store.Disciplines.GetAll())
        {
            var planned = disciplineService.PlannedHours(discipline.Id);
            if (planned < discipline.HoursPerWeek)
                result.Add(new Measure { Name = discipline.Name, Value = planned, Maximum = discipline.HoursPerWeek });
        }
        return result;
    }

    /// <summary>Les 4 hauts faits, débloqués ou non.</summary>
    public List<Achievement> Achievements()
    {
        var result = new List<Achievement>();

        result.Add(new Achievement
        {
            Title = "Complete grimoire",
            Description = "Every discipline has all its hours planned.",
            Unlocked = IncompleteDisciplines().Count == 0
        });

        var rested = true;
        foreach (var measure in MentorEndurance())
        {
            if (measure.Value > measure.Maximum * RestedLimit)
                rested = false;
        }
        result.Add(new Achievement
        {
            Title = "Rested mentors",
            Description = "No mentor above 80 % of his endurance.",
            Unlocked = rested
        });

        var allUsed = true;
        foreach (var measure in VenueOccupancy())
        {
            if (measure.Value == 0)
                allUsed = false;
        }
        result.Add(new Achievement
        {
            Title = "All venues used",
            Description = "Every venue hosts at least one training session.",
            Unlocked = allUsed
        });

        var plannedCount = 0;
        foreach (var training in _store.Trainings.GetAll())
        {
            if (!training.IsCancelled)
                plannedCount++;
        }
        result.Add(new Achievement
        {
            Title = "Flourishing academy",
            Description = "At least " + FlourishingTarget + " planned training sessions.",
            Unlocked = plannedCount >= FlourishingTarget
        });

        return result;
    }

    /// <summary>10 points par heure planifiée + 250 par haut fait débloqué.</summary>
    public int Prestige()
    {
        decimal hours = 0;
        foreach (var training in _store.Trainings.GetAll())
        {
            if (!training.IsCancelled)
                hours += training.DurationHours;
        }

        var unlocked = 0;
        foreach (var achievement in Achievements())
        {
            if (achievement.Unlocked)
                unlocked++;
        }

        return (int)(hours * PointsPerHour) + unlocked * PointsPerAchievement;
    }
}