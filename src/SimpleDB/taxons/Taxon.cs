public record Taxon(
    
string taxonID,

string parentNameUsageID, 

string? acceptedNameUsageID, 

string taxonomicStatus, 

string taxonRank, 

string scientificName, 

string? scientificNameAuthorship, 

string? language, 

string? vernacularName, 

bool? merged
)
{
    public List<Taxon> subtaxons = new List<Taxon>();

}; 
