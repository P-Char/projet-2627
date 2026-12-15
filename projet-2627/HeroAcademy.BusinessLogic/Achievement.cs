using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class Achievement
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool Unlocked { get; set; }
}
