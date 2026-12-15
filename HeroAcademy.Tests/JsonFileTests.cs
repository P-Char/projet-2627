namespace HeroAcademy.Tests;

/// <summary>Robustness of the JSON files.</summary>
public class JsonFileTests : AcademyTestBase
{
    [Fact]
    public void InvalidJsonFile_ThrowsAndTheFileIsUnchanged()
    {
        var path = Path.Combine(DataFolder, "mentors.json");
        var broken = "[ { \"Name\": \"Aldric\", ";   // the end of the file is missing
        File.WriteAllText(path, broken);

        Assert.Throws<InvalidDataException>(() => Academy.Mentors.GetAll(""));

        Assert.Equal(broken, File.ReadAllText(path));   // never overwritten
    }

    [Fact]
    public void MissingFile_GivesAnEmptyList()
    {
        Assert.Empty(Academy.Mentors.GetAll(""));
    }
}
