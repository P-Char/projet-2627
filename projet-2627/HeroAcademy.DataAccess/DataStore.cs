using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.DataAccess;

public class DataStore
{
    public DisciplineRepository Disciplines { get; set; }
    public MentorRepository Mentors { get; set; }
    public TrainingRepository Trainings { get; set; }
    public VenueRepository Venues { get; set; }

    public DataStore(string folder)
    {
        Directory.CreateDirectory(folder);
        Mentors = new MentorRepository(Path.Combine(folder, "mentors.json"));
        Disciplines = new DisciplineRepository(Path.Combine(folder, "disciplines.json"));
        Venues = new VenueRepository(Path.Combine(folder, "venues.json"));
        Trainings = new TrainingRepository(Path.Combine(folder, "trainings.json"));
    }
}