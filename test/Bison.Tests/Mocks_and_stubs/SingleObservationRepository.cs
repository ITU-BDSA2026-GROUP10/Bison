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
public class SingleObservationRepository : IObservationRepository
{
    private readonly BisonDBContext _context;
    // new BisonDBContext(Configuration.ConnectionStrings["FakeRepoTest"].ConnectionString);

    public SingleObservationRepository(/*BisonDBContext context*/)
    {
        //_context = context;
    }
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page) { 
        ObservationDTO observation = new ObservationDTO
        {
            AuthorName = author,
            Text = "I saw a penguin",
            TimeStamp = "10/25/26 12:00:00",
        };
        return Task.FromResult(new List<ObservationDTO> { observation });
    }
    public async Task<List<ObservationDTO>> ReadPosts(int page) {
        ObservationDTO observation = new ObservationDTO
        {
            AuthorName = "Raamin",
            Text = "I saw a penguin",
            TimeStamp = "10/25/26 12:00:00",
        };
        return await Task.FromResult(new List<ObservationDTO> { observation });
    }
    public async Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page)
    {
        var observationQuery = _context.Observations
        .Include(observation => observation.Author)
        .Where(observation => observation.Taxon.dwc_TaxonID == id);
        var result = await observationQuery.ToListAsync();

        return GetObservationDTOs(result);
    }
    public async Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        ObservationDTO observation = new ObservationDTO
        {
            AuthorName = "Test Name",
            Text = "I saw a penguin",
            TimeStamp = "10/25/26 12:00:00",
        };
        return await Task.FromResult(new List<ObservationDTO> { observation });
    }
    
    public Taxon ReadTaxonWithID(int id)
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
                License = obs.License,
                TimeStamp = obs.TimeStamp.ToString(),
                Taxon = obs.Taxon
            });
        }
        return posts;
    }

    public Task<int> AddPost(Observation observation)
    {
        throw new NotImplementedException();
    }
    public Observation ReadObservationWithID(int id)
    {
        throw new NotImplementedException();
    }
    public async Task<List<ObservationDTO>> ReadPosts(){ 
        throw new NotImplementedException(); 
    }
}
