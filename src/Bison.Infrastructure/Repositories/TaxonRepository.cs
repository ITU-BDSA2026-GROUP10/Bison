using Bison.Core.Models;
using Bison.Core.DTOs;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface ITaxonRepository
{
    public Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId);
    public Task<List<TaxonDTO>> GetAllTaxons ();
    public Taxon ReadTaxFromVernacularName(string VernacularName);
    public Taxon ReadTaxFromDWCName(string TaxonDWC);
    public Task<int> AddTaxonToObservation(Observation observation, Taxon taxon);
}
public class TaxonRepositoryClass : PostRepositoryClass, ITaxonRepository
{
    private readonly BisonDBContext _context;

    public TaxonRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    /// <summary>
    /// Queries the database and returns DTOs with all observations of a certain taxon or a subtaxon
    /// </summary>
    /// <param name="page">The page number used for pagination</param>
    /// <param name="TaxonId">The taxon we're filtering by</param>
    /// <returns>Returns DTOs for filtered observations</returns>
    public async Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId)
    {
        int numberOfObs = 32;

        Taxon tax;
        if (TaxonId.Contains(':'))
        {
            tax = ReadTaxFromDWCName(TaxonId);
        } else
        {
            tax = ReadTaxFromVernacularName(TaxonId);
        }    
        
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.Taxon != null && obs.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp);
        
        var result = await query.ToListAsync();

        await GetAllTaxonsForFilter(); 
        var filt = FilterWrapped.__default.filterObservations(tax, result.ToArray());

        List<Observation> paginatedObservations = new List<Observation>();
        page = ValidPageNumber(page);
        int offset = (page - 1) * 32;
        for (int j = 0; j < 32; j++) {
            if ((offset + j) < filt.Count())
            paginatedObservations.Add(filt[offset + j]);
        }

        Console.WriteLine(filt.Count());
        Console.WriteLine("paginated list count: " + paginatedObservations.Count());
        return GetObservationDTOs(paginatedObservations);
    }
    
    /// <summary>
    /// Queries the database and receives all taxons
    /// </summary>
    /// <returns>A list of all TaxonDTOs</returns>
    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        var query = _context.Taxons;

        var queryResult = await query.ToListAsync();
        var taxons = new List<TaxonDTO>();
        foreach (var taxon in queryResult)
        {
            taxons.Add(new TaxonDTO
            {
                VernacularName = taxon.VernacularName,
                dwc_TaxonID = taxon.dwc_TaxonID
            });
        }
        return taxons;
    }   

    /// <summary>
    /// Queries the database and receives all taxons
    /// </summary>
    /// <returns>A list of all taxons</returns>
    public async Task<List<Taxon>> GetAllTaxonsForFilter ()
    {
        var query = _context.Taxons;

        var queryResult = await query.ToListAsync();
        
        return queryResult;
    }   

    /// <summary>
    /// Queries the database and receives the taxon of a certain vernacular name 
    /// </summary>
    /// <param name="VernacularName">The vernacular name used for filtering</param>
    /// <returns>The taxon with the specified vernacular name</returns>
    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {
        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.VernacularName == VernacularName);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    /// <summary>
    /// Queries the database and receives the taxon of a certain dwc_TaxonID 
    /// </summary>
    /// <param name="TaxonDWC">The dwc_TaxonID used for filtering</param>
    /// <returns>The taxon with the specified dwc_TaxonID</returns>
    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {
        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.dwc_TaxonID == TaxonDWC);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    /// <summary>
    /// Adds taxon to an existing observation and updates database
    /// </summary>
    /// <param name="observation">The observation that's getting a taxon</param>
    /// <param name="taxon">The taxon being added to the observation</param>
    /// <returns>The postId of the observation</returns>
    public async Task<int> AddTaxonToObservation(Observation observation, Taxon taxon) {
        observation.Taxon = taxon;
        await _context.SaveChangesAsync();
        return observation.PostId;
    }

    /// <summary>
    /// Returns a valid page number if param is negative
    /// </summary>
    /// <param name="page">The page number we're trying to access</param>
    /// <returns>1 if param is negative, otherwise it returns param</returns>
    public int ValidPageNumber(int page) 
    {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
}