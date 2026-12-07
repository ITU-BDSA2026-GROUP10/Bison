using System.Diagnostics;
//using Microsoft.AspNetCore.Authentication;

namespace Bison.Core.Models;

public class Observation : Post
{
    public Taxon? Taxon {get; set;}

    public List<Comment>? Comments {get; set;}

    public List<Proposal>? Proposals {get; set;}

    public string License { get; set; } = "";

    public Taxon getTaxon()
    {
        Console.WriteLine("================================ Get Taxon bliver kaldt" + Taxon.ToString());
        return Taxon;
    }
}