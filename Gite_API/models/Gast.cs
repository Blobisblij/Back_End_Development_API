using System;

namespace Gite_API.models;

public class Gast : Gebruiker
{
    public string Voornaam { get; set; }
    public string Achternaam { get; set; }
    public string Leeftijd { get; set; }
    public string TelefoonNummer { get; set; }
    public string Kenteken { get; set; }

    public Gast(string voornaam, string achternaam, string leeftijd, string telefoonNummer, int gebruikerId,string gebruikersNaam, string email)
    :base(gebruikerId, gebruikersNaam, email)
    {
        Voornaam = voornaam;
        Achternaam = achternaam;
        Leeftijd = leeftijd;
        TelefoonNummer = telefoonNummer;
    }
}