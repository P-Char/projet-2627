using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class TrainingView
{
    public Training Training { get; set; } // recuperer les info du models Training
    public string DisciplineName { get; set; } = "";
    public string MentorName { get; set; } = "";
    public string VenueName { get; set; } = "";
    public HeroClass HeroClass { get; set; }   // couleur de la carte dans le calendrier

    // Pour les colonnes de la grille
    public int Id
    {
        get { return Training.Id; }
    }

    public string DayText
    {
        get { return DisplayNames.Of(Training.WeekDay); }
    }

    public string StartText
    {
        get { return Training.StartTime.ToString("HH:mm"); }
    }

    public string EndText
    {
        get { return Training.EndTime.ToString("HH:mm"); }
    }

    public string TimeText
    {
        get { return StartText + " - " + EndText; }
    }

    public string CancellationReason
    {
        get { return Training.CancellationReason ?? "";  }
    }

    public string StatusText
    {
        get { return DisplayNames.Of(Training.Status); }
    }


}