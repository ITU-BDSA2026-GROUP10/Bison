namespace Bison.Core.Models;
public class Author 
{
    public required int AuthorId {get; set;}
    public required string Name {get; set;}
    public required string Email {get; set;}
    public ICollection<Post>? Posts {get; set;}
    public IList<int>? FavoritePosts { get; set; }
    public bool? IsDeleted { get; set; } = false;

}