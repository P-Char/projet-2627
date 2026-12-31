namespace HeroAcademy.Models;

// Les énumérations de l'académie. Elles sont enregistrées en texte dans le JSON ("Mage" plutôt que 1)
// grâce au JsonStringEnumConverter de JsonRepository.
// ATTENTION : l'ordre compte. Une liste déroulante remplie avec Enum.GetValues se lit avec (Type)SelectedIndex.

/// <summary>Les quatre classes de héros (d'un mentor ou d'une discipline).</summary>
public enum HeroClass
{
    Warrior,
    Mage,
    Ranger,
    Cleric,
}

/// <summary>Les jours d'entraînement : du lundi au vendredi (l'académie est fermée le week-end).</summary>
public enum WeekDay
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
}

/// <summary>L'état d'un entraînement : planifié ou annulé (voir R10).</summary>
public enum TrainingStatus
{
    Planned,
    Cancelled,
}

/// <summary>Les cinq types de lieux d'entraînement.</summary>
public enum VenueType
{
    Arena,
    Library,
    Forest,
    Forge,
    Sanctuary,
}
