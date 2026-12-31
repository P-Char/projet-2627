namespace HeroAcademy.DataAccess;

/// <summary>
/// Crée les quatre dépôts. C'est le SEUL endroit qui connaît les noms des fichiers :
/// pour passer un jour à une base de données, on réécrirait l'intérieur des dépôts
/// sans toucher au reste de l'application.
/// </summary>
public class DataStore
{
    /// <summary>Le dépôt des disciplines (disciplines.json).</summary>
    public DisciplineRepository Disciplines { get; set; }

    /// <summary>Le dépôt des mentors (mentors.json).</summary>
    public MentorRepository Mentors { get; set; }

    /// <summary>Le dépôt des entraînements (trainings.json).</summary>
    public TrainingRepository Trainings { get; set; }

    /// <summary>Le dépôt des lieux (venues.json).</summary>
    public VenueRepository Venues { get; set; }

    /// <summary>Crée le dossier des données s'il n'existe pas, puis un dépôt par fichier.</summary>
    public DataStore(string folder)
    {
        Directory.CreateDirectory(folder);   // ne fait rien si le dossier existe déjà
        Mentors = new MentorRepository(Path.Combine(folder, "mentors.json"));
        Disciplines = new DisciplineRepository(Path.Combine(folder, "disciplines.json"));
        Venues = new VenueRepository(Path.Combine(folder, "venues.json"));
        Trainings = new TrainingRepository(Path.Combine(folder, "trainings.json"));
    }
}
