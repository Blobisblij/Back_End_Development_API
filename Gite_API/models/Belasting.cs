namespace Gite_API.models;

public class Belasting
{
    public string Naam { get; set; }
    public string Becschrijving{ get; set; }
    public float FlatTax { get; set; }
    public float PercentTax { get; set; }

    public Belasting(string naam, string becschrijving, float flatTax, float percentTax)
    {
        Naam = naam;
        Becschrijving = becschrijving;
        FlatTax = flatTax;
        PercentTax = percentTax;
    }
}