using System;
using System.Collections.Generic;

namespace Gite_API.models;

public class Reservering
{
    public int Id { get; set;}
    public Gast HoofdGast { get; set;}
    public Gast[] MedeOvernachtende{ get; set;}
    public DateTime StartDatum{ get; set;}
    public DateTime EindDatum{ get; set;}
    public Accommodatie[] Accommodaties { get; set; }
    public Faciliteit[] Faciliteiten { get; set;}

    public Reservering(int id,Gast hoofdGast, Gast[] medeOvernachtende, DateTime startDatum, DateTime eindDatum,Accommodatie[] accommodities, Faciliteit[] faciliteiten)
    {
        Id = id;
        HoofdGast = hoofdGast;
        MedeOvernachtende = medeOvernachtende;
        StartDatum = startDatum;
        EindDatum = eindDatum;
        Accommodaties = accommodities;
        Faciliteiten = faciliteiten;
    }
}