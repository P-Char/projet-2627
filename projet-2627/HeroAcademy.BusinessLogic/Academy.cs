using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

/// <summary>
/// La porte d'entrée de la couche métier. Program.cs crée UNE seule Academy et la donne à MainForm,
/// qui la transmet aux autres fenêtres. L'Academy crée le DataStore et tous les services.
/// </summary>
public class Academy
{
    /// <summary>F1 : les mentors (R8, R9).</summary>
    public MentorService Mentors { get; }

    /// <summary>F2 : les disciplines (R8, R9).</summary>
    public DisciplineService Disciplines { get; }

    /// <summary>F3 : les lieux (R8, R9).</summary>
    public VenueService Venues { get; }

    /// <summary>F4 : les entraînements (R1 à R7, R10).</summary>
    public TrainingService Trainings { get; }

    /// <summary>F6 : le tableau de la guilde (prestige, hauts faits, jauges).</summary>
    public DashBoardService DashBoard { get; }

    /// <summary>F7 : l'export des feuilles de route en CSV.</summary>
    public ExportService Export { get; }

    /// <summary>Crée le DataStore à partir du dossier des données, puis chaque service avec ce même DataStore.</summary>
    public Academy(string dataFolder)
    {
        var store = new DataStore(dataFolder);
        Mentors = new MentorService(store);
        Disciplines = new DisciplineService(store);
        Venues = new VenueService(store);
        Trainings = new TrainingService(store);
        DashBoard = new DashBoardService(store);
        Export = new ExportService(store);
    }
}
