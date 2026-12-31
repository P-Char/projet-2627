using HeroAcademy.Models;

namespace HeroAcademy.BusinessLogic;

/// <summary>
/// Objet d'affichage : un entraînement AVEC les noms de sa discipline, de son mentor et de son lieu,
/// pour que la grille et le calendrier n'affichent pas des identifiants. Construit par TrainingService.GetAll.
/// </summary>
public class TrainingView
{
    /// <summary>L'entraînement lui-même (identifiants, heures, statut...).</summary>
    public Training Training { get; set; }

    /// <summary>Le nom de la discipline (il n'existe pas dans Training : il est rempli par GetAll).</summary>
    public string DisciplineName { get; set; } = "";

    /// <summary>Le nom du mentor (rempli par GetAll).</summary>
    public string MentorName { get; set; } = "";

    /// <summary>Le nom du lieu (rempli par GetAll).</summary>
    public string VenueName { get; set; } = "";

    /// <summary>La classe de la discipline : donne la couleur de la carte dans le calendrier.</summary>
    public HeroClass HeroClass { get; set; }

    // Les propriétés suivantes servent de « passerelles » vers Training pour les colonnes de la grille :
    // DataPropertyName n'accepte qu'une propriété DIRECTE ("DayText", pas "Training.WeekDay").

    /// <summary>L'identifiant de l'entraînement (pour resélectionner la ligne).</summary>
    public int Id
    {
        get { return Training.Id; }
    }

    /// <summary>Le jour, en texte.</summary>
    public string DayText
    {
        get { return DisplayNames.Of(Training.WeekDay); }
    }

    /// <summary>L'heure de début, au format 08:30.</summary>
    public string StartText
    {
        get { return Training.StartTime.ToString("HH:mm"); }
    }

    /// <summary>L'heure de fin, au format 10:30.</summary>
    public string EndText
    {
        get { return Training.EndTime.ToString("HH:mm"); }
    }

    /// <summary>Le créneau complet, par exemple « 08:30 - 10:30 ».</summary>
    public string TimeText
    {
        get { return StartText + " - " + EndText; }
    }

    /// <summary>Le motif d'annulation (chaîne vide s'il n'y en a pas).</summary>
    public string CancellationReason
    {
        get { return Training.CancellationReason ?? ""; }
    }

    /// <summary>Le statut, en texte.</summary>
    public string StatusText
    {
        get { return DisplayNames.Of(Training.Status); }
    }
}
