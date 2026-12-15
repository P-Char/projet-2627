using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public static class Timetable
{
    public static readonly TimeOnly Opening = new TimeOnly(8, 0);
    public static readonly TimeOnly Closing = new TimeOnly(18, 0); 
    public const int StepMinutes  = 30;
    public const decimal OpeningHoursPerWeek = 50;


    public static List<TimeOnly> Hours()
    {
        var hours = new List<TimeOnly>();
        var hour = Opening;
        while (hour <= Closing)
        {
            hours.Add(hour);
            hour = hour.AddMinutes(StepMinutes);
        }
        return hours;
    }
    
    public static bool Overlap(TimeOnly start1, TimeOnly end1, TimeOnly start2, TimeOnly end2)
    {
        return start1 < end2 && end1 < start2;
    }
}