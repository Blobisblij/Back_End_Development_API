using System.Collections.Generic;

namespace Gite_API.models;

public class Rekening
{
    public float Balans { get; set; }
    public float TotaalKosten { get; set; }
    public List<Korting> Kortingen { get; set; }
    public List<Betaling> Betalingen { get; set; }
    public Reservering Reservering { get; set; }
}