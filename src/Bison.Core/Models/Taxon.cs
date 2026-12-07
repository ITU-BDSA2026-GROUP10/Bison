namespace Bison.Core.Models;
public class Taxon
{
    public int TaxonId {get; set;}
    public string dwc_TaxonID {get; set;} = "";
    public string? VernacularName {get; set;}
    public Taxon? Parent {get; set;}
    public ICollection<Taxon>? Children {get; set;}

    public bool isSubTaxon(Taxon taxon)
    {
        if (taxon == this)
        {
            return true;
        }
        if(VernacularName != null)
        {
            Console.WriteLine( "--------------------------------" + taxon.VernacularName);
        } else
        {
            Console.WriteLine( "--------------------------------" + taxon.dwc_TaxonID);
        }
        Console.WriteLine("Is taxon.Children null? " + taxon.Children);
        if(taxon.Children == null)
        {
            Console.WriteLine("NO CHILDREN!!!!");
            return false;
        }
        Console.WriteLine(taxon.Children.Contains(this));
        Console.WriteLine("Children size " + taxon.Children.Count());
        return taxon.Children.Contains(this);
    }
}