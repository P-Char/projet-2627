namespace HeroAcademy.BusinessLogic;

/// <summary>Les constantes de l'horaire, la liste des heures et la formule du chevauchement, écrites UNE seule fois.</summary>
public static class Timetable
{
    /// <summary>Heure d'ouverture de l'académie.</summary>
    public static readonly TimeOnly Opening = new TimeOnly(8, 0);

    /// <summary>Heure de fermeture de l'académie.</summary>
    public static readonly TimeOnly Closing = new TimeOnly(18, 0);

    /// <summary>Le pas des créneaux : 30 minutes.</summary>
    public const int StepMinutes = 30;

    /// <summary>Heures d'ouverture d'un lieu par semaine : 10 h par jour x 5 jours.</summary>
    public const decimal OpeningHoursPerWeek = 50;

    /// <summary>08:00, 08:30 ... 18:00 : le contenu des listes déroulantes « Start » et « End ».</summary>
    public static List<TimeOnly> Hours()
    {
        var hours = new List<TimeOnly>();
        var hour = Opening;
        while (hour <= Closing)   // <= : 18:00 est inclus, pour pouvoir FINIR à 18:00
        {
            hours.Add(hour);
            hour = hour.AddMinutes(StepMinutes);   // TimeOnly est immuable : il faut réaffecter
        }
        return hours;
    }

    /// <summary>Vrai si l'heure tombe pile sur une demi-heure (08:00, 08:30...). Utilisé par R1.</summary>
    public static bool IsOnStep(TimeOnly time)
    {
        return time.Second == 0 && time.Minute % StepMinutes == 0;
    }

    /// <summary>
    /// Deux créneaux DU MÊME JOUR se chevauchent si et seulement si chacun commence avant la fin de l'autre.
    /// 10:00-12:00 et 12:00-14:00 ne se chevauchent PAS. C'est l'appelant qui vérifie que le jour est le même.
    /// </summary>
    public static bool Overlap(TimeOnly start1, TimeOnly end1, TimeOnly start2, TimeOnly end2)
    {
        return start1 < end2 && start2 < end1;
    }
}
