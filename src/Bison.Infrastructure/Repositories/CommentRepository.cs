using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface ICommentRepository
{
    public Task<int> AddComments(Comment comment);
    public Task<List<CommentDTO>> ReadCommentsWithID(int ID);
    public Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int page);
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
    public async Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Author.Name == author)
            .OrderByDescending(comment => comment.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetCommentDTOs(result);
    }
    public async Task<List<CommentDTO>> ReadCommentsWithID(int ID)
    {
        var commentQuery = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Observation.PostId == ID);

        var result = await commentQuery.ToListAsync();

        return GetCommentDTOs(result);
    }

    public async Task DeleteCommentsByAuthor(string author, int page)
    {
        var comments = await ReadCommentsByAuthor(author, page);
        
        foreach (var comment in comments)
        {
            var commentid = comment.PostId;
            var com = await _context.Posts.FindAsync(commentid);
            if (com is null) {
                throw new Exception("Unable to find the comment");
            }
            com.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }
}