using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface IObservationRepository
{
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page);
    public Task<List<ObservationDTO>> ReadPosts(int page);
    public Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page);
    public Task<List<ObservationDTO>> ReadPostWithID(int ID);
}

public class ObservationRepositoryClass : PostRepositoryClass, IObservationRepository
{
    private readonly BisonDBContext _context;

    public ObservationRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Observations
            .Include(observation => observation.Author) //maybe this needs to be changed idk
            .Where(observation => observation.Author.Name == author)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetObservationDTO(result);
    }

    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int numberOfObs = 32;
        
        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();
       
        return GetObservationDTO(result);
    }

    public async Task <List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/) 
    {
        //var observationsList = new List <ObservationDTO>();
        
        var observationQuery = _context.Observations
        .Include(observation => observation.Author)
        .Where(observation => observation.Taxon.dwc_TaxonID == id);
        var result = await observationQuery.ToListAsync();

        return GetObservationDTO(result);
    }

    public async Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID);

        var result = await observationQuery.ToListAsync();
        
        return GetObservationDTO(result);
    }
}