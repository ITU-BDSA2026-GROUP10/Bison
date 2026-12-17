using System.Globalization;

namespace Bison.Core.Models;

public class Post
{
    public required int PostId { get; set; }
    public required Author Author { get; set; }
    public required string Text { get; set; }
    public required DateTime TimeStamp { get; set; }
    public bool? IsDeleted { get; set; } = false;
}