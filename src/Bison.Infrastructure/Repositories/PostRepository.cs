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
    public Task<Boolean> DoesThisAuthorExist(string authorName);
    public Task<int> GetAuthorIdFromAuthor(string authorName, string authorEmail);
    public int GetMaxAuthorId();

    public Task<int> AddAuthor(Author author, int authorId);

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


    public async Task<Author> GetAuthorFromDatabase(string name, string email)
    {
        var author = await _context.Authors
            .FirstOrDefaultAsync(a => a.Email == email);

        if (author != null)
        {
            return author;
        }

        int authorId = GetMaxAuthorId() + 1;
        author = new Author{AuthorId = authorId, Name = name, Email = email};
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return author;
    }

    public async Task<bool> DoesThisAuthorExist (string name)
    {
        var query = _context.Posts.Where(post => post.Author.Name == name);

        var result = await query.ToListAsync();
        
        if (result.Count == 0)
        {
            return false;
        } else {
            return true;
        }
    }

    public async Task<int> GetAuthorIdFromAuthor(string name, string email)
    {
        var authorExists = await DoesThisAuthorExist(name);
        if (authorExists)
        {
            var query = _context.Authors
            .Where(auth => auth.Email == email);
            
            var result = await query.ToListAsync();
            var auth = result.FirstOrDefault();
            return auth.AuthorId;
        } else
        {
            return GetMaxAuthorId() + 1;
        }
    }

    public int GetMaxAuthorId()
    {
        //int max = _context.Observations.Max(row => row.Author.AuthorId);
        int max = _context.Authors.Max(author => author.AuthorId);
        
        return max;
    }

    public async Task<int> AddAuthor(Author author, int authorId)
    {
        if (author.AuthorId == 0 && authorId != 0){author.AuthorId = authorId;}
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return author.AuthorId;
    }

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
                if(obs.Taxon.VernacularName != null && obs.Taxon.VernacularName != "")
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