namespace HeroAcademy.BusinessLogic;

/// <summary>Une mesure affichée par une jauge, par exemple « Aldric : 18 h sur 20 h ».</summary>
public class Measure
{
    /// <summary>Le nom affiché à gauche de la jauge (mentor, lieu ou discipline).</summary>
    public string Name { get; set; } = "";

    /// <summary>La valeur actuelle (heures planifiées ou réservées).</summary>
    public decimal Value { get; set; }

    /// <summary>Le maximum (endurance, 50 h d'ouverture, heures par semaine).</summary>
    public decimal Maximum { get; set; }
}
