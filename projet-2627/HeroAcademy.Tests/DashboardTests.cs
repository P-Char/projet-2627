namespace HeroAcademy.Tests;

/// <summary>F6 : le prestige et les hauts faits.</summary>
public class DashboardTests : AcademyTestBase
{
    /// <summary>Sans aucun entraînement, seul « Rested mentors » est obtenu : 0 h × 10 + 1 × 250 = 250.</summary>
    [Fact]
    public void PrestigeWithoutAnySession_Is250()
    {
        // Un de chaque, mais aucun entraînement :
        // la discipline est incomplète, le lieu n'est pas utilisé, moins de 25 entraînements,
        // et le mentor est reposé (0 h) : seul « Rested mentors » est obtenu.
        AddMentor("Aldric");
        AddDiscipline("Ancient runes");
        AddVenue("Arcane Library");

        Assert.Equal(250, Academy.DashBoard.Prestige());

        var unlocked = 0;
        foreach (var achievement in Academy.DashBoard.Achievements())
        {
            if (achievement.Unlocked)
                unlocked++;
        }
        Assert.Equal(1, unlocked);
    }
}
