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
    public Task DeleteCommentsByAuthor(string author, int page);
    public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult);
}

public class CommentRepositoryClass : PostRepositoryClass, ICommentRepository
{

    private readonly BisonDBContext _context;

    public CommentRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds comment to a authors post and a existing observation
    /// and updates the database
    /// </summary>
    /// <param name="comment">The comment to add</param>
    /// <returns>The postId of the added comment</returns>
    public async Task<int> AddComments(Comment comment)
    {
        comment.Author.Posts?.Add(comment);
        comment.Observation.Comments?.Add(comment);
        await _context.Posts.AddAsync(comment);
        await _context.Comments.AddAsync(comment);
        await _context.SaveChangesAsync();
        return comment.PostId;
    }

    /// <summary>
    /// Converts a list comments to a list of CommentDTOs
    /// </summary>
    /// <param name="queryResult">The list of comments to convert</param>
    /// <returns>A list of CommentDTOs</returns>
    public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult)
    {
        List<CommentDTO> comments = new List<CommentDTO>();

        foreach (var comment in queryResult)
        {
            comments.Add(new CommentDTO
            {
                PostId = comment.PostId,
                AuthorName = comment.Author.Name,
                Text = comment.Text,
                TimeStamp = comment.TimeStamp.ToString()
            });
        }

        return comments;
    }

    /// <summary>
    /// Queries the database to retrieve comments made by a specific author
    /// </summary>
    /// <param name="author">The author the comments are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of CommentDTOs for the specified author</returns>
    public async Task<List<CommentDTO>> ReadCommentsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => (comment.Author.Name == author || comment.Author.Email == author)
            && comment.IsDeleted == false)
            .OrderByDescending(comment => comment.TimeStamp)
            .Skip((page - 1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetCommentDTOs(result);
    }

    /// <summary>
    /// Queries the database to retrieve comments for a specific observation
    /// </summary>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>A list of CommentDTOs for the specified observation</returns>
    public async Task<List<CommentDTO>> ReadCommentsWithID(int ID)
    {
        var commentQuery = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => comment.Observation.PostId == ID
            && comment.IsDeleted == false);

        var result = await commentQuery.ToListAsync();

        return GetCommentDTOs(result);
    }

    /// <summary>
    /// Marks comments as deleted by a specific author and updates the database
    /// </summary>
    /// <param name="author">The author the comments are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <exception cref="Exception">Thrown when comment cannot be found</exception>
    public async Task DeleteCommentsByAuthor(string author, int page)
    {
        var comments = await GetComments(author, page);

        foreach (var comment in comments)
        {
            var commentid = comment.PostId;
            var com = await _context.Posts.FindAsync(commentid);
            if (com is null)
            {
                throw new Exception("Unable to find the comment");
            }
            com.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Queries the database to retrieve comments by a specific author
    /// </summary>
    /// <param name="author">The author the comments are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of comments for the specified author</returns>
    private async Task<List<Comment>> GetComments(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Comments
            .Include(comment => comment.Author)
            .Where(comment => (comment.Author.Name == author || comment.Author.Email == author) && comment.IsDeleted != true)
            .OrderByDescending(comment => comment.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return result;
    }
}