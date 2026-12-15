using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.Models;

public static class DisplayNames
{
    public static string Of(HeroClass heroClass)
    {
        switch (heroClass)
        {
            case HeroClass.Cleric: return "Cleric";
            case HeroClass.Mage: return "Mage";
            case HeroClass.Ranger: return "Ranger";
            default: return "Warrior";
        }
    }

    public static string Of(VenueType type)
    {
        switch (type)
        {
            case VenueType.Arena: return "Arena";
            case VenueType.Library: return "Library";
            case VenueType.Forest: return "Forest";
            case VenueType.Forge: return "Forge";
            default: return "Sanctuary";
        }
    }

    public static string Of(WeekDay day)
    {
        switch (day)
        {
            case WeekDay.Monday: return "Monday";
            case WeekDay.Tuesday: return "Tuesday";
            case WeekDay.Wednesday: return "Wednesday";
            case WeekDay.Thursday: return "Thursday";
            default: return "Friday";
        }
    }

    public static string Of(TrainingStatus status)
    {
        switch (status)
        {
            case TrainingStatus.Planned: return "Planned";
            default: return "Cancelled";
        }
    }
}