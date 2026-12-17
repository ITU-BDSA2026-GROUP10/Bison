namespace Bison.Core.DTOs;

public class ObservationDTO : PostDTO
{
    public string? Taxon { get; set; } = "";
    public string? License { get; set; } = "";
    public bool? IsDeleted {get; set;} = false; 
}