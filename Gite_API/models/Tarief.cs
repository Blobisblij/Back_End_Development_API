using System;

namespace Gite_API.models;

public class Tarief
{
    public int TariefID { get; set; }
    public string Beschrijving { get; set; }
    public float PrijsPerEenheide { get; set; }
    public string Eenheid { get; set; }
    public Tarief(int tariefID, string beschrijving, float prijsPerEenheide, string eenheid)
    {
        TariefID = tariefID;
        Beschrijving = beschrijving;
        PrijsPerEenheide = prijsPerEenheide;
        Eenheid = eenheid;
    }
}