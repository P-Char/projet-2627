namespace HeroAcademy.Tests;

/// <summary>La robustesse des fichiers JSON.</summary>
public class JsonFileTests : AcademyTestBase
{
    /// <summary>Un fichier JSON abîmé lève une InvalidDataException et n'est jamais réécrit.</summary>
    [Fact]
    public void InvalidJsonFile_ThrowsAndTheFileIsUnchanged()
    {
        var path = Path.Combine(DataFolder, "mentors.json");
        var broken = "[ { \"Name\": \"Aldric\", ";   // la fin du fichier manque
        File.WriteAllText(path, broken);

        Assert.Throws<InvalidDataException>(() => Academy.Mentors.GetAll(""));

        Assert.Equal(broken, File.ReadAllText(path));   // jamais écrasé
    }

    /// <summary>Un fichier absent donne une liste vide (premier démarrage).</summary>
    [Fact]
    public void MissingFile_GivesAnEmptyList()
    {
        Assert.Empty(Academy.Mentors.GetAll(""));
    }
}
