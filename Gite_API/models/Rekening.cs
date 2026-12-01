using System.Collections.Generic;

namespace Gite_API.models;

public class Rekening
{
    public float Balans;
    public float TotaalKosten;
    public List<Korting> Kortingen;
    public List<Betaling> Betalingen;
    public Reservering Reservering;
}