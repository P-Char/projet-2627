using HeroAcademy.Models;

namespace HeroAcademy.Tests;

/// <summary>R1 to R7 and R10: the rules of the training sessions.</summary>
public class TrainingRulesTests : AcademyTestBase
{
    // Data shared by all the tests of this class (created again before EACH test)
    private readonly Mentor _aldric;
    private readonly Mentor _morgane;
    private readonly Discipline _runes;     // needs a Library, 10 apprentices, 20 h per week
    private readonly Venue _library;        // Library, 30 seats
    private readonly Venue _tower;          // Library, 30 seats

    public TrainingRulesTests()
    {
        _aldric = AddMentor("Aldric");
        _morgane = AddMentor("Morgane");
        _runes = AddDiscipline("Ancient runes");
        _library = AddVenue("Arcane Library");
        _tower = AddVenue("Star Tower");
    }

    // ---------- R2: the venue ----------

    [Fact]
    public void TwoSessionsThatFollowEachOther_SameVenue_AreAccepted()
    {
        Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Plan(_runes, _morgane, _library, 12, 0, 14, 0);   // starts exactly when the first one ends

        Assert.Equal(2, Academy.Trainings.GetAll(true).Count);
    }

    [Fact]
    public void SessionInsideAnother_SameVenue_IsRejectedR2()
    {
        Plan(_runes, _aldric, _library, 10, 0, 14, 0);

        AssertRule("R2", () => Plan(_runes, _morgane, _library, 11, 0, 12, 0));
    }

    // ---------- R3: the mentor ----------

    [Fact]
    public void SameMentor_TwoVenues_OverlappingSlots_IsRejectedR3()
    {
        Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R3", () => Plan(_runes, _aldric, _tower, 11, 0, 13, 0));
    }

    // ---------- R4 and R5: the venue fits the discipline ----------

    [Fact]
    public void VenueTooSmall_IsRejectedR4()
    {
        var closet = AddVenue("Broom Closet", VenueType.Library, 5);   // 5 seats for 10 apprentices

        AssertRule("R4", () => Plan(_runes, _aldric, closet, 10, 0, 12, 0));
    }

    [Fact]
    public void WrongVenueType_IsRejectedR5()
    {
        var arena = AddVenue("Arena of the Brave", VenueType.Arena, 30);   // the runes need a Library

        AssertRule("R5", () => Plan(_runes, _aldric, arena, 10, 0, 12, 0));
    }

    // ---------- R1: the time slot ----------

    [Theory]
    [InlineData(7, 0, 9, 0)]      // starts before 08:00
    [InlineData(17, 0, 18, 30)]   // ends after 18:00
    [InlineData(12, 0, 10, 0)]    // ends before it starts
    [InlineData(10, 15, 11, 0)]   // 10:15 is not on a half hour
    public void InvalidSlot_IsRejectedR1(int startHour, int startMinute, int endHour, int endMinute)
    {
        AssertRule("R1", () => Plan(_runes, _aldric, _library, startHour, startMinute, endHour, endMinute));
    }

    // ---------- R6: the endurance of the mentor ----------

    [Fact]
    public void EnduranceReachedExactly_IsAccepted()
    {
        var tired = AddMentor("Brunhilde", 4);
        Plan(_runes, tired, _library, 8, 0, 10, 0);
        Plan(_runes, tired, _library, 10, 0, 12, 0);   // 2 h + 2 h = 4 h for an endurance of 4 h

        Assert.Equal(4, Academy.Mentors.PlannedHours(tired.Id));
    }

    [Fact]
    public void EnduranceExceeded_IsRejectedR6()
    {
        var tired = AddMentor("Brunhilde", 4);
        Plan(_runes, tired, _library, 8, 0, 10, 0);

        AssertRule("R6", () => Plan(_runes, tired, _library, 10, 0, 12, 30));   // 2 h + 2.5 h = 4.5 h
    }

    // ---------- R7: the hours of the discipline ----------

    [Fact]
    public void DisciplineHoursExceeded_IsRejectedR7()
    {
        var blessings = AddDiscipline("Blessings", 10, VenueType.Library, 2);   // only 2 h per week
        Plan(blessings, _aldric, _library, 8, 0, 10, 0);

        AssertRule("R7", () => Plan(blessings, _aldric, _library, 10, 0, 11, 0));
    }

    // ---------- Cancelled sessions and self-comparison ----------

    [Fact]
    public void OverlapWithCancelledSession_IsAccepted()
    {
        var first = Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Academy.Trainings.Cancel(first.Id, "Dragon attack");

        Plan(_runes, _aldric, _library, 10, 0, 12, 0);   // same venue, same mentor, same slot

        Assert.Equal(2, Academy.Trainings.GetAll(true).Count);
    }

    [Fact]
    public void UpdateWithoutChangingTheSlot_IsAccepted()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        Academy.Trainings.Update(training);   // must not conflict with itself (R2, R3, R6, R7)

        Assert.Single(Academy.Trainings.GetAll(true));
    }

    // ---------- R10: the life cycle ----------

    [Fact]
    public void ReactivateWhenTheSlotWasTaken_IsRejectedR2()
    {
        var first = Plan(_runes, _aldric, _library, 10, 0, 12, 0);
        Academy.Trainings.Cancel(first.Id, "Flu");
        Plan(_runes, _morgane, _library, 10, 0, 12, 0);   // someone else takes the venue

        AssertRule("R2", () => Academy.Trainings.Reactivate(first.Id));
    }

    [Fact]
    public void CancelWithoutReason_IsRejectedR10()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R10", () => Academy.Trainings.Cancel(training.Id, "   "));
    }

    [Fact]
    public void DeletePlannedSession_IsRejectedR10()
    {
        var training = Plan(_runes, _aldric, _library, 10, 0, 12, 0);

        AssertRule("R10", () => Academy.Trainings.Delete(training.Id));
    }
}
