using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.Models;

public class Discipline : Entity
{
    public string Name { get; set; } = "";
    public HeroClass HeroClass { get; set; }
    public int Apprentices { get; set; } = 1;
    public VenueType RequiredVenue { get; set; } 
    public decimal HoursPerWeek { get; set; } = 1;

    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass);  }
    }

    public string RequiredVenueText
    {
        get { return DisplayNames.Of(RequiredVenue); }
    }

    public override string ToString()
    {
        return Name;
    }
}