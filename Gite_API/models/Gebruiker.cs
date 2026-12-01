namespace Gite_API.models;

public abstract class Gebruiker
{
    public int GebruikerID { get; set; }
    public string GebruikersNaam { get; set; }
    public string Email { get; set; }

    public Gebruiker(int gebruikerId,string gebruikersNaam, string email)
    {
        GebruikerID = gebruikerId;
        GebruikersNaam = gebruikersNaam;
        Email = email;
    }

    public Gebruiker()
    {
        //TODO Voor alle subclasses de constructor afmaken
    }
}