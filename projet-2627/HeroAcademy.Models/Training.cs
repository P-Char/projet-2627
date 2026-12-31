namespace HeroAcademy.Models;

/// <summary>
/// Un entraînement relie une discipline, un mentor et un lieu sur un créneau.
/// On garde les IDENTIFIANTS, pas les objets : c'est TrainingView qui ajoute les noms pour l'affichage.
/// </summary>
public class Training : Entity
{
    /// <summary>Identifiant de la discipline (doit exister).</summary>
    public int DisciplineId { get; set; }

    /// <summary>Identifiant du mentor (doit exister).</summary>
    public int MentorId { get; set; }

    /// <summary>Identifiant du lieu (doit exister).</summary>
    public int VenueId { get; set; }

    /// <summary>Jour de l'entraînement, du lundi au vendredi.</summary>
    public WeekDay WeekDay { get; set; }

    /// <summary>Heure de début (voir R1).</summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>Heure de fin (voir R1).</summary>
    public TimeOnly EndTime { get; set; }

    /// <summary>Planifié ou annulé (R10).</summary>
    public TrainingStatus Status { get; set; } = TrainingStatus.Planned;

    /// <summary>Motif d'annulation : obligatoire quand l'entraînement est annulé, vide sinon.</summary>
    public string CancellationReason { get; set; } = "";

    /// <summary>
    /// Propriété calculée (non enregistrée) : la durée en heures.
    /// Attention : TimeOnly - TimeOnly « fait le tour de l'horloge » quand la fin est avant le début :
    /// il faut vérifier R1 avant de s'y fier.
    /// </summary>
    public decimal DurationHours
    {
        get { return (decimal)(EndTime - StartTime).TotalHours; }
    }

    /// <summary>Propriété calculée (non enregistrée) : vrai si l'entraînement est annulé.</summary>
    public bool IsCancelled
    {
        get { return Status == TrainingStatus.Cancelled; }
    }
}
