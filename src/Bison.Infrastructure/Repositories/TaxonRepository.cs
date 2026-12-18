using Bison.Core.Models;
using Bison.Core.DTOs;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface ITaxonRepository
{
    public Task<List<ObservationDTO>> FilterByTaxon(int page, string TaxonId);
    public Taxon ReadTaxonWithID(int id);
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
            .Where(obs => obs.Taxon != null && obs.IsDeleted == false /*&& (obs.Taxon.dwc_TaxonID == TaxonId || obs.Taxon.VernacularName == TaxonId)*/)
            .OrderByDescending(observation => observation.TimeStamp);
            //.Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        var result = await query.ToListAsync();

        //var taxons = await GetAllTaxonsAGAIN(); //IK SLET - FÅR FILTER TIL AT VIRKE
        await GetAllTaxonsForFilter(); //IK SLET - FÅR FILTER TIL AT VIRKE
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
        return GetObservationDTOs(paginatedObservations/*filt.ToList<Observation>()*/);
    }

    public Taxon ReadTaxonWithID(int id)
    {
        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.TaxonId == id);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }
    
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

    public async Task<List<Taxon>> GetAllTaxonsForFilter ()
    {
        var query = _context.Taxons;

        var queryResult = await query.ToListAsync();
        
        return queryResult;
    }   

    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {

        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.VernacularName == VernacularName);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {

        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.dwc_TaxonID == TaxonDWC);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    public async Task<int> AddTaxonToObservation(Observation observation, Taxon taxon) {
        //var ob = ReadObservationWithID(id);
        observation.Taxon = taxon;
        await _context.SaveChangesAsync();
        return observation.PostId;
    }

    public int ValidPageNumber(int page) 
    {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
}