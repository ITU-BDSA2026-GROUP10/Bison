using Bison.Core.Models;

namespace Bison.Core.DTOs;
public class ObservationDTO
{ //TODO: DOUBLE CHECK THIS 
    public int PostID { get; set; }
    public int AuthorID { get; set; }
    public required string AuthorName { get; set; }
    //public int AuthorID {get; set;}
    public string Text { get; set; } = "";
    public required string TimeStamp { get; set; }
    //public string? PhotoPath {get; set;}
    public string Taxon { get; set; } = "";
    public string License { get; set; } = "";
    public bool? IsDeleted { get; set; } = false;
}