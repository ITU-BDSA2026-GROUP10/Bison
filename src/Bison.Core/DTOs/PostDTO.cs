namespace Bison.Core.DTOs;

abstract public class PostDTO
{
    public required int PostId {get; set;}
    public required string Text {get; set;} = "";
    public required string TimeStamp {get; set;}
    public required string AuthorName {get; set;}
}