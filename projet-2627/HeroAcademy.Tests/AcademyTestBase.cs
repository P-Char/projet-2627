using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>
/// Base de tous les tests : chaque test reçoit une académie TOUTE NEUVE dans son propre dossier temporaire,
/// supprimé à la fin du test (Dispose). Les tests ne se gênent donc jamais entre eux.
/// </summary>
public abstract class AcademyTestBase : IDisposable
{
    protected string DataFolder { get; }
    protected Academy Academy { get; }

    /// <summary>S'exécute AVANT chaque test : crée un dossier vide au nom unique (Guid) et une Academy dessus.</summary>
    protected AcademyTestBase()
    {
        DataFolder = Path.Combine(Path.GetTempPath(), "HeroAcademyTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(DataFolder);
        Academy = new Academy(DataFolder);
    }

    /// <summary>S'exécute APRÈS chaque test : supprime le dossier et ses fichiers JSON.</summary>
    public void Dispose()
    {
        Directory.Delete(DataFolder, true);
    }

    /// <summary>Ajoute un mentor valide (Mage, niveau 10) et le renvoie avec son identifiant.</summary>
    protected Mentor AddMentor(string name, decimal endurance = 20)
    {
        var mentor = new Mentor { Name = name, HeroClass = HeroClass.Mage, Level = 10, MaxEndurance = endurance };
        Academy.Mentors.Add(mentor);
        return mentor;   // le dépôt lui a donné son Id
    }

    /// <summary>Ajoute une discipline valide (par défaut : 10 apprentis, Bibliothèque, 20 h par semaine).</summary>
    protected Discipline AddDiscipline(string name, int apprentices = 10, VenueType requiredVenue = VenueType.Library, decimal hoursPerWeek = 20)
    {
        var discipline = new Discipline
        {
            Name = name,
            HeroClass = HeroClass.Mage,
            Apprentices = apprentices,
            RequiredVenue = requiredVenue,
            HoursPerWeek = hoursPerWeek
        };
        Academy.Disciplines.Add(discipline);
        return discipline;
    }

    /// <summary>Ajoute un lieu valide (par défaut : Bibliothèque de 30 places).</summary>
    protected Venue AddVenue(string name, VenueType type = VenueType.Library, int capacity = 30)
    {
        var venue = new Venue { Name = name, Type = type, Capacity = capacity };
        Academy.Venues.Add(venue);
        return venue;
    }

    /// <summary>Un entraînement qui n'est PAS encore enregistré.</summary>
    protected static Training NewTraining(Discipline discipline, Mentor mentor, Venue venue, WeekDay day,
                                          int startHour, int startMinute, int endHour, int endMinute)
    {
        return new Training
        {
            DisciplineId = discipline.Id,
            MentorId = mentor.Id,
            VenueId = venue.Id,
            WeekDay = day,
            StartTime = new TimeOnly(startHour, startMinute),
            EndTime = new TimeOnly(endHour, endMinute)
        };
    }

    /// <summary>Planifie un entraînement (le lundi) et le renvoie, avec son Id.</summary>
    protected Training Plan(Discipline discipline, Mentor mentor, Venue venue, int startHour, int startMinute, int endHour, int endMinute)
    {
        var training = NewTraining(discipline, mentor, venue, WeekDay.Monday, startHour, startMinute, endHour, endMinute);
        Academy.Trainings.Schedule(training);
        return training;
    }

    /// <summary>Vérifie que l'action est refusée par la règle donnée ("R2", "R10"...).</summary>
    protected static void AssertRule(string rule, Action action)
    {
        var ex = Assert.Throws<BusinessRuleException>(action);
        Assert.Contains(rule + ":", ex.Message);   // "R1:" ne correspond pas à "R10:"
    }
}
