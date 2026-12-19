using HeroAcademy.DataAccess;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class ExportService
{
    private readonly TrainingService _trainings;

    public ExportService(DataStore store)
    {
        _trainings = new TrainingService(store);
    }

    public int ExportMentorSchedules(string folder)
    {
        var views = _trainings.GetAll(false);
        var doneMentors = new List<int>();
        var header = new string[] { "Day", "Start", "End", "Discipline", "Venue" };
        var count = 0;

        foreach (var view in views)
        {
            var mentorId = view.Training.MentorId;
            if (doneMentors.Contains(mentorId))
                continue;
            doneMentors.Add(mentorId);

            var lines = new List<string[]>();
            foreach (var other in views)
            {
                if (other.Training.MentorId == mentorId)
                    lines.Add(new string[] { other.DayText, other.StartText, other.EndText, other.DisciplineName, other.VenueName });
            }

            var fileName = "feuille_de_route_" + SafeName(view.MentorName) + ".csv";
            CsvFile.Write(Path.Combine(folder, fileName), header, lines);
            count++;
        }
        return count;   
    }

    private static string SafeName(string name)
    {
        foreach (var cha in Path.GetInvalidFileNameChars())
            name = name.Replace(cha, '_');
        return name;
    }

}