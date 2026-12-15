namespace HeroAcademy.Models;

public class Venue : Entity
{
    public string Name { get; set; } = "";
    public VenueType Type { get; set; }
    public int Capacity { get; set; } = 1;

    public string TypeText
    {
        get { return DisplayNames.Of(Type); }
    }

    public override string ToString()
    {
        return Name + " (" + Capacity + " seats)";
    }
}