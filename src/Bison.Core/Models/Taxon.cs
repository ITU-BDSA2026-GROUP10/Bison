namespace Bison.Core.Models;
public class Taxon
{
    public int TaxonId {get; set;}
    public string dwc_TaxonID {get; set;} = "";
    public string? VernacularName {get; set;}
    public Taxon? Parent {get; set;}
    public ICollection<Taxon>? Children {get; set;}

    public bool isSubTaxon(Taxon root)
    {
        /*if (taxon == this)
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
        return taxon.Children.Contains(this);*/
        /*if(this == root)
        {
            return true;
        } else if (this.Children != null && this.Children.Count() > 0)
        {
            foreach (var child in this.Children)
            {
                return child.isSubTaxon(root);
            }
            return false;
        } else
        {
            return false;
        }*/
        if(this == root)
        {
            return true;
        } 

        var parent = this.Parent;
        while (parent != null) {
            if (parent == root) {
                return true;
            }
            parent = parent.Parent;
        }
        return false;
    }
}