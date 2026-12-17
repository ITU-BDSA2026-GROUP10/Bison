namespace Bison.Core.DTOs;

public class ProposalDTO : PostDTO
{ 
    public int AuthorID {get; set;}
    public string Taxon {get; set;} = "";
}