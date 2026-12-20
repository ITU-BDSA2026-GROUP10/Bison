using Bison.Core.Models;
using Bison.Core.DTOs;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;

namespace Bison.Infrastructure.Repositories;

public interface IPostRepository
{
    public int GetMaxPostId();

    public Task<Author> GetAuthorFromDatabase(string name, string email);
    public Task<Boolean> DoesThisAuthorExist(Author author);

    public List<ObservationDTO> GetObservationDTOs(List<Observation> queryResult);
    public Task DeleteAuthor(Author author);
    public Task AnonymizeAuthor(Author author);
}
public class PostRepositoryClass : IPostRepository
{
    private readonly BisonDBContext _context;

    public PostRepositoryClass(BisonDBContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Returns the maximum post id if there are any posts, otherwise it returns 1
    /// This can be used to determine a new postid when creating a new post
    /// </summary>
    /// <returns>The integer which is the max post id</returns>
    public int GetMaxPostId()
    {
        int max;
        if (_context.Posts.Count() > 0)
        {
            max = _context.Posts.Max(row => row.PostId);
        } else
        {
            max = 1; 
        }
        
        return max;
    }

    /// <summary>
    /// Used to get the author model from their email, which is unique
    /// This is useful for authorization in viewmodels
    /// In case the author doens't exist in the database they are simply created here even though it violates seperation of concern
    /// </summary>
    /// <param name="name">The name of the requested author</param>
    /// <param name="email">The unique email of the requested author</param>
    /// <returns>An Author model type which contains model data</returns>
    public async Task<Author> GetAuthorFromDatabase(string name, string email)
    {
        var author = await _context.Authors
            .FirstOrDefaultAsync(a => a.Email == email);

        if (author != null)
        {
            return author;
        }

        author = new Author{Name = name, Email = email};

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return author;
    }

    /// <summary>
    /// This checks whether an author already exists
    /// </summary>
    /// <param name="author">An Author model type</param>
    /// <returns>True if the query returns a result otherwise it returns false</returns>
    public async Task<bool> DoesThisAuthorExist (Author author)
    {
        var query = _context.Posts.Where(post => post.Author.Name == author.Name);

        var result = await query.ToListAsync();
        
        if (result.Count == 0)
        {
            return false;
        } else {
            return true;
        }
    }

    /// <summary>
    /// This is the translation layer transforming a result of a query with a list of observations into the dto's
    /// This is useful for integration with service layer.
    /// In order to return the correct taxons in observations they are checked for null values for vernacular name
    /// </summary>
    /// <param name="queryResult">A query with a list of observations </param>
    /// <returns>A list of the observations as DTO's</returns>
    public List<ObservationDTO> GetObservationDTOs(List<Observation> queryResult)
    {
        var posts = new List<ObservationDTO>();
        if (queryResult.Count == 0)
        {
            return posts;
        }
        foreach (var obs in queryResult)
        {
            string t = "";
            if (obs.Taxon != null)
            {
                if(obs.Taxon.VernacularName != null)
                {
                    t = obs.Taxon.VernacularName;
                } else
                {
                    t = obs.Taxon.dwc_TaxonID;
                }
            }
            
            posts.Add(new ObservationDTO
            {
                PostId = obs.PostId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                License = obs.License,
                TimeStamp = obs.TimeStamp.ToString(),
                Taxon = t,
                IsDeleted = obs.IsDeleted
            });
        }
        return posts;
    }

    /// <summary>
    /// This sets an Authors isDeleted value to true and their name to "DeletedUser" so these values can be used in filtering other queries
    /// </summary>
    /// <param name="author">An Author model type</param>
    /// <exception cref="Exception">Throws exception if the author doens't exist</exception>
    public async Task DeleteAuthor(Author author)
    {
        var authid = author.AuthorId;
        var auth = await _context.Authors.FindAsync(authid);
        if (auth is null) {
            throw new Exception("Unable to find the author");
        }
        auth.IsDeleted = true;
        auth.Name = "DeletedUser";
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// This sets an Authors name to "DeletedUser" so the value can be used in filtering other queries
    /// </summary>
    /// <param name="author">An Author model type</param>
    /// <exception cref="Exception"> Throws exception if the author doens't exist </exception>
    public async Task AnonymizeAuthor(Author author)
    {
        var authid = author.AuthorId;
        var auth = await _context.Authors.FindAsync(authid);
        if (auth is null)
        {
            throw new Exception("Unable to find the author");
        }
        auth.Name = "DeletedUser";
        await _context.SaveChangesAsync();
    }
}