using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface ITaxonRepository
{
    public Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId);
}
public class TaxonRepositoryClass : ITaxonRepository
{
    private readonly BisonDBContext _context;

    public TaxonRepositoryClass(BisonDBContext context)
    {
        _context = context;
    }

    public async Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId)
    {
        int numberOfObs = 32;
        
        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.Taxon.dwc_TaxonID == TaxonId || obs.Taxon.VernacularName == TaxonId)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();
       
        //return GetObservationDTO(result);
        return null;
    }
}