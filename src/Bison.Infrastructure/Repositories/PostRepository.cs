using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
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
    public Task<int> GetAuthorIdFromAuthor(Author author);
    public int GetMaxAuthorId();

    public Task<int> AddAuthor(Author author, int authorId);
    public Task<List<ObservationDTO>> ReadPosts();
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
        int max = _context.Posts.Max(row => row.PostId);
        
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

        author = new Author{Name = email.Split("@")[0], Email = email};

        await AddAuthor(author, author.AuthorId);
        /*
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();*/

        return author;
    }

    public async Task<bool> DoesThisAuthorExist (Author author)
    {
        var query = _context.Posts.Where(post => post.Author.Name == author.Name);
        //var query2 = _context.Authors.Where(auth => auth.AuthorId == author.AuthorId);

        var result = await query.ToListAsync();
        
        if (result.Count == 0)
        {
            return false;
        } else {
            return true;
        }
    }

    public async Task<int> GetAuthorIdFromAuthor(Author author)
    {
        var authorExists = await DoesThisAuthorExist(author);
        if (authorExists)
        {
            var query = _context.Authors
            .Where(auth => auth.AuthorId == author.AuthorId);
            
            var result = await query.ToListAsync();
            var auth = result.FirstOrDefault();
            return author.AuthorId;
        } else
        {
            return GetMaxAuthorId() + 1;
        }
    }

    public int GetMaxAuthorId()
    {
        int max = _context.Observations.Max(row => row.AuthorId);
        
        return max;
    }

    private async Task<bool> IsUserNameTaken(string name)
    {
         var query = _context.Authors
            .Where(author => author.Name == name);
        var result = await query.ToListAsync();

        if (result.Any() || result != null)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public async Task<int> AddAuthor(Author author, int authorId)
    {
        if (author.AuthorId == 0 && authorId != 0){author.AuthorId = authorId;}
        var userNameIsTaken = await IsUserNameTaken(author.Name);
        if (userNameIsTaken) { 
            throw new Exception("Choose a different username");}
        else
        {
            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author.AuthorId;
        }
    }

    public List<ObservationDTO> GetObservationDTO(List<Observation> queryResult)
    {
        var posts = new List<ObservationDTO>();
        if (queryResult.Count == 0)
        {
            return posts;
        }
        foreach (var obs in queryResult)
        {
            posts.Add(new ObservationDTO
            {
                PostID = obs.PostId,
                AuthorID = obs.Author.AuthorId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                //make timestamp an int!
                License = obs.License,
                TimeStamp = obs.TimeStamp.ToString(),
                Taxon = obs.Taxon,
                IsDeleted = obs.IsDeleted
            });
        }
        return posts;
    }

    public async Task<List<ObservationDTO>> ReadPosts()
    {
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();
       
        return GetObservationDTO(result);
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
                TimeStamp = comment.TimeStamp.ToString(),
                IsDeleted = comment.IsDeleted
            });
        }

        return comments;
    }

    public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult)
    {
        var proposals = new List<ProposalDTO>();

        foreach (var proposal in queryResult)
        {
            string t;
            if (proposal.Taxon.VernacularName == null)
            {
                t = proposal.Taxon.dwc_TaxonID;
            }
            else
            {
                t = proposal.Taxon.VernacularName;
            }
            proposals.Add(new ProposalDTO
            {
                AuthorName = proposal.Author.Name,
                Text = proposal.Text,
                Taxon = t,
                TimeStamp = proposal.TimeStamp.ToString(), 
                IsDeleted = proposal.IsDeleted
            });
        }

        return proposals;
    }

    public async Task DeleteAuthor(Author author)
    {
        var authid = author.AuthorId;
        var auth = await _context.Authors.FindAsync(authid);
        if (auth is null)
        {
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