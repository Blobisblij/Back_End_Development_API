namespace Gite_API.models;

public class Gite : Accommodatie
{
    public string Adres { get; set; }
    public int HoeveelheidSlaapPlekken { get; set; }

    public Gite(string adres, int hoeveelheidSlaapPlekken,bool Beschikbaar, string Reden, string Naam,string Beschrijving,int AccommodatieID)
    :base(Beschikbaar, Reden, Naam, Beschrijving, AccommodatieID)
    {
        Adres = adres;
        HoeveelheidSlaapPlekken = hoeveelheidSlaapPlekken;
    }

}