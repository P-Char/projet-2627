using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>R8 et R9 pour les mentors.</summary>
public class MentorServiceTests : AcademyTestBase
{
    /// <summary>R8 : un nom déjà utilisé, même écrit en minuscules, est refusé.</summary>
    [Fact]
    public void NameAlreadyUsed_InLowerCase_IsRejectedR8()
    {
        AddMentor("Aldric");

        AssertRule("R8", () => AddMentor("aldric"));
    }

    /// <summary>R9 : un mentor qui a un entraînement annulé ne peut pas être supprimé.</summary>
    [Fact]
    public void DeleteMentorWithCancelledSession_IsRejectedR9()
    {
        var mentor = AddMentor("Morgane");
        var discipline = AddDiscipline("Fireballs");
        var venue = AddVenue("Arcane Library");
        var training = Plan(discipline, mentor, venue, 10, 0, 12, 0);
        Academy.Trainings.Cancel(training.Id, "Holidays");

        AssertRule("R9", () => Academy.Mentors.Delete(mentor.Id));   // même annulé, il compte encore
    }

    /// <summary>Un mentor sans entraînement peut être supprimé.</summary>
    [Fact]
    public void DeleteMentorWithoutSession_IsAccepted()
    {
        var mentor = AddMentor("Sylas");

        Academy.Mentors.Delete(mentor.Id);

        Assert.Empty(Academy.Mentors.GetAll(""));
    }
}
