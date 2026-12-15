using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.Models;

public class Training : Entity
{
    public int DisciplineId {  get; set; }
    public int MentorId { get; set; }
    public int VenueId { get; set; }
    public WeekDay WeekDay { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TrainingStatus Status { get; set; } = TrainingStatus.Planned;
    public string CancellationReason { get; set; } = "";


    public string TimeText
    {
        get { return StartTime + " - " + EndTime ; }
    }

    public decimal DurationHours
    {
        get { return (decimal)(EndTime - StartTime).TotalHours; }
    }

    public bool IsCancelled
    {
        get { return Status  == TrainingStatus.Cancelled; }
    }
}