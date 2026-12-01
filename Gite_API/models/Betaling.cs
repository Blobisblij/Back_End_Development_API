namespace Gite_API.models;

public class Betaling
{
    public float hoeveelheid { get; set; }

    public Betaling(float hoeveelheid)
    {
        this.hoeveelheid = hoeveelheid;
    }
}