using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
namespace Bison.Tests.MocksAndStubs;
// https://moleseyhill.com/2009-07-06-unit-testing-with-repository-pattern.html
public class FakePostRepository : IPostRepository
{
    private readonly BisonDBContext _context;
    // new BisonDBContext(Configuration.ConnectionStrings["FakeRepoTest"].ConnectionString);

    public FakePostRepository()
    { }

    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int numberOfObs = 32;

        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page - 1) * numberOfObs).Take(numberOfObs);

        // Execute the query and store the results
        var result = await query.ToListAsync();

        return GetObservationDTOs(result);
    }
    public List<ObservationDTO> GetObservationDTOs(List<Observation> queryResult)
    {
        var posts = new List<ObservationDTO>();
        foreach (var obs in queryResult)
        {
            posts.Add(new ObservationDTO
            {
                PostID = obs.PostId,
                AuthorID = obs.Author.AuthorId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                TimeStamp = obs.TimeStamp.ToString()
            });
        }
        return posts;
    }
    /*public List<CommentDTO> GetCommentDTOs(List<Comment> queryResult)
    {
        throw new NotImplementedException();
    }
    public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadPosts()
    {
        throw new NotImplementedException();
    }*/
    public Observation ReadObservationWithID(int id)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/)
    {
        throw new NotImplementedException();
    }
    public Taxon ReadTaxonWithID(int id)
    {
        throw new NotImplementedException();
    }
    //The following are simply not written yet:
    public async Task<List<ProposalDTO>> ReadProposalsWithID(int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ObservationDTO>> ReadPostWithID(int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int p)
    {
        throw new NotImplementedException();
    }

    public async Task<List<CommentDTO>> ReadCommentsWithID(int p)
    {
        throw new NotImplementedException();
    }

    public int GetMaxPostId() { return 0; }
    public Task<int> AddPost(Observation obs)
    {
        throw new NotImplementedException();
    }
    public Task<Boolean> DoesThisAuthorExist(Author author)
    {
        throw new NotImplementedException();
    }
    public Task<int> GetAuthorIdFromAuthor(Author author)
    {
        throw new NotImplementedException();
    }

    public Task<Author> GetAuthorFromDatabase(string name, string email)
    {
        throw new NotImplementedException();
    }

    public int GetMaxAuthorId() { return 0; }


    public Task<int> AddAuthor(Author author, int authorId)
    {
        throw new NotImplementedException();
    }
    public Task<int> AddComments(Comment comment)
    {
        throw new NotImplementedException();
    }
    public Task<int> AddProposals(Proposal proposal)
    {
        throw new NotImplementedException();
    }
    public Task<int> AddFavorites(Author author, int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<ObservationDTO>> GetFavoritesFromAuthor(Author author)
    {
        throw new NotImplementedException();
    }

    public Task<List<TaxonDTO>> GetAllTaxons()
    {
        throw new NotImplementedException();
    }

    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {
        throw new NotImplementedException();
    }
    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {
        throw new NotImplementedException();
    }

    public Task<int> RemoveFavorites(Author author, int id)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAuthor(Author author)
    {
        throw new NotImplementedException();
    }
    public Task AnonymizeAuthor(Author author)
    {
        throw new NotImplementedException();
    }
}