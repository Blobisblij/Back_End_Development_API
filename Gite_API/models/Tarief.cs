using System;

namespace Gite_API.models;

public class Tarief
{
    public string Beschrijving { get; set; }
    public float PrijsPerEenheide { get; set; }
    public string Eenheid { get; set; }
}