namespace HeroAcademy.Models;

/// <summary>
/// Traduit chaque valeur d'énumération en texte affichable (grilles, listes déroulantes, messages).
/// Les textes affichés sont en anglais (contrainte du projet) : on les change ici, et seulement ici.
/// </summary>
public static class DisplayNames
{
    /// <summary>Le texte d'une classe de héros.</summary>
    public static string Of(HeroClass heroClass)
    {
        switch (heroClass)
        {
            case HeroClass.Cleric: return "Cleric";
            case HeroClass.Mage: return "Mage";
            case HeroClass.Ranger: return "Ranger";
            default: return "Warrior";
        }
    }

    /// <summary>Le texte d'un type de lieu.</summary>
    public static string Of(VenueType type)
    {
        switch (type)
        {
            case VenueType.Arena: return "Arena";
            case VenueType.Library: return "Library";
            case VenueType.Forest: return "Forest";
            case VenueType.Forge: return "Forge";
            default: return "Sanctuary";
        }
    }

    /// <summary>Le texte d'un jour de la semaine.</summary>
    public static string Of(WeekDay day)
    {
        switch (day)
        {
            case WeekDay.Monday: return "Monday";
            case WeekDay.Tuesday: return "Tuesday";
            case WeekDay.Wednesday: return "Wednesday";
            case WeekDay.Thursday: return "Thursday";
            default: return "Friday";
        }
    }

    /// <summary>Le texte d'un statut d'entraînement.</summary>
    public static string Of(TrainingStatus status)
    {
        switch (status)
        {
            case TrainingStatus.Planned: return "Planned";
            default: return "Cancelled";
        }
    }
}
