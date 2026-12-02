using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface ICommentRepository
{
    public Task<int> AddComments(Comment comment);
}

public class CommentRepositoryClass : PostRepositoryClass, ICommentRepository
{

    private readonly BisonDBContext _context;

    public CommentRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<int> AddComments(Comment comment)
    {
        comment.Author.Posts?.Add(comment);
        comment.Observation.Comments?.Add(comment);
        await _context.Posts.AddAsync(comment);
        await _context.Comments.AddAsync(comment);
        // _context.Add(comment);
        await _context.SaveChangesAsync();
        return comment.PostId;
    } 

    public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult)
    {
        List<CommentDTO> comments = new List<CommentDTO>();
        
        foreach (var comment in queryResult)
        {
            comments.Add(new CommentDTO
            {
                ObservationID = comment.PostId,
                AuthorID = comment.AuthorId,
                AuthorName = comment.Author.Name,
                Text = comment.Text,
                TimeStamp = comment.TimeStamp.ToString()
            });
        }

        return comments;
    }
}