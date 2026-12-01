using System;

namespace Gite_API.models;

public class Gast : Gebruiker
{
    public string Voornaam { get; set; }
    public string Achternaam { get; set; }
    public string Leeftijd { get; set; }
    public string TelefoonNummer { get; set; }
    public string Kenteken { get; set; }
    
}