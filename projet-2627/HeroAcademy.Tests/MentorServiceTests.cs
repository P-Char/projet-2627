using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>R8 and R9 for the mentors.</summary>
public class MentorServiceTests : AcademyTestBase
{
    [Fact]
    public void NameAlreadyUsed_InLowerCase_IsRejectedR8()
    {
        AddMentor("Aldric");

        AssertRule("R8", () => AddMentor("aldric"));
    }

    [Fact]
    public void DeleteMentorWithCancelledSession_IsRejectedR9()
    {
        var mentor = AddMentor("Morgane");
        var discipline = AddDiscipline("Fireballs");
        var venue = AddVenue("Arcane Library");
        var training = Plan(discipline, mentor, venue, 10, 0, 12, 0);
        Academy.Trainings.Cancel(training.Id, "Holidays");

        AssertRule("R9", () => Academy.Mentors.Delete(mentor.Id));   // even cancelled, it still counts
    }

    [Fact]
    public void DeleteMentorWithoutSession_IsAccepted()
    {
        var mentor = AddMentor("Sylas");

        Academy.Mentors.Delete(mentor.Id);

        Assert.Empty(Academy.Mentors.GetAll(""));
    }
}
