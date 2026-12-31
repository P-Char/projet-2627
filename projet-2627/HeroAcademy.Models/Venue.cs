namespace HeroAcademy.Models;

/// <summary>Un lieu d'entraînement : un type et un nombre de places.</summary>
public class Venue : Entity
{
    /// <summary>Nom du lieu : obligatoire et unique (R8).</summary>
    public string Name { get; set; } = "";

    /// <summary>Type du lieu (comparé au lieu requis par la discipline, R5).</summary>
    public VenueType Type { get; set; }

    /// <summary>Nombre de places, au moins 1 (R4).</summary>
    public int Capacity { get; set; } = 1;

    /// <summary>Propriété calculée (non enregistrée) : le texte du type pour la grille.</summary>
    public string TypeText
    {
        get { return DisplayNames.Of(Type); }
    }

    /// <summary>Texte affiché dans une liste déroulante : le nom et la capacité, pour aider à choisir (R4).</summary>
    public override string ToString()
    {
        return Name + " (" + Capacity + " seats)";
    }
}
