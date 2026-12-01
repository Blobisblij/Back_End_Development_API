using System;
using System.Collections.Generic;

namespace Gite_API.models;

public class Reservering
{
    public int Id { get; set; }
    public Gast HoofdGast;
    public Gast MedeOvernachtende;
    public DateTime StartDatum;
    public DateTime EindDatum;
    public List<Accommodatie> Accommodaties;
    public List<Faciliteit> Faciliteiten;
}