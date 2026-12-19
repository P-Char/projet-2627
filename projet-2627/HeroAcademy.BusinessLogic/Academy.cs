using HeroAcademy.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class Academy
{
    public MentorService Mentors { get; }
    public DisciplineService Disciplines { get; }
    public VenueService Venues { get; }
    public ExportService Exports { get; }
    public TrainingService Trainings { get; }
    public DashBoardService DashBoardServices { get; }

    public Academy(string dataFolder)
    {
        var store = new DataStore(dataFolder);
        Mentors = new MentorService(store);
        Disciplines = new DisciplineService(store);
        Venues = new VenueService(store);
        Exports = new ExportService(store);
        Trainings = new TrainingService(store);
        DashBoardServices = new DashBoardService(store);
    }
}