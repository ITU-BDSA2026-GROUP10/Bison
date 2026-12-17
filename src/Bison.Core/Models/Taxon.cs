namespace Bison.Core.Models;
public class Taxon
{
    public required int TaxonId {get; set;}
    public required string dwc_TaxonID {get; set;} = "";
    public string? VernacularName {get; set;}
    public Taxon? Parent {get; set;}
    public ICollection<Taxon>? Children {get; set;}

    public bool isSubTaxon(Taxon root)
    {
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