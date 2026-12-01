using System;
using System.Collections.Generic;

namespace Gite_API.models;

public class Reservering
{
    public int Id {get; set;}
    public Gast HoofdGast {get; set;}
    public Gast MedeOvernachtende{get; set;}
    public DateTime StartDatum{get; set;}
    public DateTime EindDatum{get; set;}
    public List<Accommodatie> Accommodaties {get; set; }
    public List<Faciliteit> Faciliteiten {get; set;}
}