using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>
/// Base of all the tests: each test gets a BRAND-NEW academy in its own temporary folder,
/// deleted at the end of the test (Dispose). So the tests never get in each other's way.
/// </summary>
public abstract class AcademyTestBase : IDisposable
{
    protected string DataFolder { get; }
    protected Academy Academy { get; }

    // Runs BEFORE each test
    protected AcademyTestBase()
    {
        DataFolder = Path.Combine(Path.GetTempPath(), "HeroAcademyTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(DataFolder);
        Academy = new Academy(DataFolder);
    }

    // Runs AFTER each test
    public void Dispose()
    {
        Directory.Delete(DataFolder, true);
    }

    protected Mentor AddMentor(string name, decimal endurance = 20)
    {
        var mentor = new Mentor { Name = name, HeroClass = HeroClass.Mage, Level = 10, MaxEndurance = endurance };
        Academy.Mentors.Add(mentor);
        return mentor;   // the repository has given it its Id
    }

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

    protected Venue AddVenue(string name, VenueType type = VenueType.Library, int capacity = 30)
    {
        var venue = new Venue { Name = name, Type = type, Capacity = capacity };
        Academy.Venues.Add(venue);
        return venue;
    }

    /// <summary>A training session that is NOT saved yet.</summary>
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

    /// <summary>Schedules a training session (on Monday) and returns it, with its Id.</summary>
    protected Training Plan(Discipline discipline, Mentor mentor, Venue venue, int startHour, int startMinute, int endHour, int endMinute)
    {
        var training = NewTraining(discipline, mentor, venue, WeekDay.Monday, startHour, startMinute, endHour, endMinute);
        Academy.Trainings.Schedule(training);
        return training;
    }

    /// <summary>Checks that the action is refused by the given rule ("R2", "R10"...).</summary>
    protected static void AssertRule(string rule, Action action)
    {
        var ex = Assert.Throws<BusinessRuleException>(action);
        Assert.Contains(rule + ":", ex.Message);   // "R1:" does not match "R10:"
    }
}
