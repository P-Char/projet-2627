using HeroAcademy.DataAccess;

namespace HeroAcademy.BusinessLogic;

/// <summary>F7 : une feuille de route CSV par mentor, avec ses entraînements planifiés.</summary>
public class ExportService
{
    // Réutilisé pour obtenir les entraînements planifiés, avec les noms et déjà triés
    private readonly TrainingService _trainings;

    /// <summary>Comme tous les services, reçoit le DataStore ; il crée un TrainingService sur ce même DataStore.</summary>
    public ExportService(DataStore store)
    {
        _trainings = new TrainingService(store);
    }

    /// <summary>
    /// Écrit dans le dossier un fichier "feuille_de_route_[nom].csv" par mentor qui a au moins un entraînement planifié.
    /// Renvoie le nombre de fichiers créés.
    /// </summary>
    public int ExportMentorSchedules(string folder)
    {
        var views = _trainings.GetAll(false);   // planifiés seulement, triés par jour puis par heure
        var doneMentors = new List<int>();
        var header = new string[] { "Day", "Start", "End", "Discipline", "Venue" };
        var count = 0;

        foreach (var view in views)
        {
            var mentorId = view.Training.MentorId;
            if (doneMentors.Contains(mentorId))
                continue;   // ce mentor a déjà son fichier
            doneMentors.Add(mentorId);

            // Toutes les lignes de ce mentor (l'ordre jour / heure est conservé)
            var lines = new List<string[]>();
            foreach (var other in views)
            {
                if (other.Training.MentorId == mentorId)
                    lines.Add(new string[] { other.DayText, other.StartText, other.EndText, other.DisciplineName, other.VenueName });
            }

            var fileName = "feuille_de_route_" + SafeName(view.MentorName) + ".csv";
            CsvFile.Write(Path.Combine(folder, fileName), header, lines);   // l'écriture se fait dans DataAccess
            count++;
        }
        return count;
    }

    /// <summary>Un nom comme "Aldric/Brave" casserait le chemin : les caractères interdits deviennent "_".</summary>
    private static string SafeName(string name)
    {
        foreach (var character in Path.GetInvalidFileNameChars())
            name = name.Replace(character, '_');
        return name;
    }
}
