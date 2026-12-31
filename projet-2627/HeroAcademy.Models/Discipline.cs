namespace HeroAcademy.Models;

/// <summary>Ce qui est enseigné : un nombre d'apprentis, un type de lieu et des heures par semaine.</summary>
public class Discipline : Entity
{
    /// <summary>Nom de la discipline : obligatoire et unique (R8).</summary>
    public string Name { get; set; } = "";

    /// <summary>Classe de héros formée (sert aussi à colorer le calendrier).</summary>
    public HeroClass HeroClass { get; set; }

    /// <summary>Nombre d'apprentis inscrits, au moins 1 (comparé à la capacité du lieu, R4).</summary>
    public int Apprentices { get; set; } = 1;

    /// <summary>Type de lieu nécessaire (R5).</summary>
    public VenueType RequiredVenue { get; set; }

    /// <summary>Heures prévues par semaine : multiple de 0,5 et plus grand que 0 (R7).</summary>
    public decimal HoursPerWeek { get; set; } = 1;

    /// <summary>Propriété calculée (non enregistrée) : le texte de la classe pour la grille.</summary>
    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass); }
    }

    /// <summary>Propriété calculée (non enregistrée) : le texte du lieu requis pour la grille.</summary>
    public string RequiredVenueText
    {
        get { return DisplayNames.Of(RequiredVenue); }
    }

    /// <summary>Texte affiché quand une discipline est placée dans une liste déroulante.</summary>
    public override string ToString()
    {
        return Name;
    }
}
