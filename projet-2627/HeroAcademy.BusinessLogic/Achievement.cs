namespace HeroAcademy.BusinessLogic;

/// <summary>Un haut fait du tableau de la guilde (F6), rempli par DashboardService.</summary>
public class Achievement
{
    /// <summary>Le titre du haut fait (« Rested mentors »...).</summary>
    public string Title { get; set; } = "";

    /// <summary>La condition à remplir, affichée sous le titre.</summary>
    public string Description { get; set; } = "";

    /// <summary>Vrai si le haut fait est obtenu (carte dorée et 250 points de prestige).</summary>
    public bool Unlocked { get; set; }
}
