namespace Gite_API.models;

public class Faciliteit
{
    public int FaciliteitId { get; set; }
    public string Naam { get; set; }
    public string Becschrijving { get; set; }

    public Faciliteit(int faciliteitId, string naam, string becschving)
    {
        FaciliteitId = faciliteitId;
        Naam = naam;
        Becschrijving = becschving;
    }
}