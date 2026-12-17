namespace Bison.Core.DTOs;

public class ObservationDTO : PostDTO
{ //TODO: DOUBLE CHECK THIS 
    public int AuthorID { get; set; }
    public string Taxon { get; set; } = "";
    public string License { get; set; } = "";
}