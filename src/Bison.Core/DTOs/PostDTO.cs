namespace Bison.Core.DTOs;

abstract public class PostDTO
{
    public int PostId {get; set;}
    public string Text {get; set;} = "";
    public required string TimeStamp {get; set;}
    public required string AuthorName {get; set;}
}