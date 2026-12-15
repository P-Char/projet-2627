namespace HeroAcademy.Tests;

/// <summary>F6: prestige and achievements.</summary>
public class DashboardTests : AcademyTestBase
{
    [Fact]
    public void PrestigeWithoutAnySession_Is250()
    {
        // One of each, but no training session:
        // the discipline is incomplete, the venue is unused, fewer than 25 sessions,
        // and the mentor is rested (0 h): only "Rested mentors" is unlocked.
        AddMentor("Aldric");
        AddDiscipline("Ancient runes");
        AddVenue("Arcane Library");

        Assert.Equal(250, Academy.DashBoardServices.Prestige());

        var unlocked = 0;
        foreach (var achievement in Academy.DashBoardServices.Achievements())
        {
            if (achievement.Unlocked)
                unlocked++;
        }
        Assert.Equal(1, unlocked);
    }
}
