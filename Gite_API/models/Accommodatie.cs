namespace Gite_API.models;

public abstract class Accommodatie
{
    public bool Beschikbaar { get; set; }
    public string Reden { get; set; }
    public string Naam { get; set; }
    public string Becschrijving { get; set; }
    public int AccommodatieID { get; set; }
}