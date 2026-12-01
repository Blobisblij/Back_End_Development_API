using System;

namespace Gite_API.models;

public class Korting
{
    public string Naam { get; set; }
    public string Becschrijving{ get; set; }
    public float FlatDiscount { get; set; }
    public float PercentDiscount { get; set; }
}