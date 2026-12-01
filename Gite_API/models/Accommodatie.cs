namespace Gite_API.models;

public abstract class Accommodatie
{
    public bool Beschikbaar { get; set; }
    public string Reden { get; set; }
    public string Naam { get; set; }
    public string Beschrijving { get; set; }
    public int AccommodatieID { get; set; }

    public Accommodatie(bool Beschikbaar, string Reden, string Naam,string Beschrijving,int AccommodatieID)
    {
        this.Beschrijving = Beschrijving;
        this.Reden = Reden;
        this.Naam = Naam;
        this.Beschrijving = Beschrijving;
        this.AccommodatieID = AccommodatieID;
    }
}