namespace HeroAcademy.Models;

/// <summary>Un mentor donne des entraînements, dans la limite de son endurance (heures par semaine).</summary>
public class Mentor : Entity
{
    /// <summary>Nom du mentor : obligatoire et unique (R8).</summary>
    public string Name { get; set; } = "";

    /// <summary>Surnom facultatif (« the Brave »). Même nom que dans les fichiers JSON.</summary>
    public string NickName { get; set; } = "";

    /// <summary>Classe de héros du mentor.</summary>
    public HeroClass HeroClass { get; set; }

    /// <summary>Niveau, de 1 à 99.</summary>
    public int Level { get; set; } = 1;

    /// <summary>Endurance : nombre maximal d'heures d'entraînement par semaine, de 1 à 30 (R6).</summary>
    public decimal MaxEndurance { get; set; } = 1;

    /// <summary>Propriété calculée (lecture seule, donc non enregistrée) : le texte de la colonne « Class ».</summary>
    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass); }
    }

    /// <summary>Texte affiché quand un mentor est placé dans une liste déroulante.</summary>
    public override string ToString()
    {
        return Name;
    }
}
