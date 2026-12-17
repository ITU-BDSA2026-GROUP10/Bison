namespace Bison.Core.DTOs;
public class AuthorDTO
{
    public required int AuthorID {get; set;}
    public required string Name {get; set;}
    public required string Email {get; set;}
    public ICollection<PostDTO>? Posts {get; set;}
    public IList<int>? FavoritePosts { get; set; }
    public bool? IsDeleted { get; set; } = false;
}