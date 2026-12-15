using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HeroAcademy.Models;

public class Mentor : Entity
{
    public string Name { get; set; } = "";
    public string NickName { get; set; } = "The Brave";
    public int Level { get; set; } = 1;
    public HeroClass HeroClass { get; set; }
    public decimal MaxEndurance { get; set; } = 1;

    public string ClassText
    {
        get { return DisplayNames.Of(HeroClass); }
    }

    public override string ToString()
    {
        return Name;
    }
}