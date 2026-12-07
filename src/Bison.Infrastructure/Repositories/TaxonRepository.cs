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
    public Taxon ReadTaxonWithID(int id);
    public Task<List<TaxonDTO>> GetAllTaxons ();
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
        
        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.Taxon != null /*&& (obs.Taxon.dwc_TaxonID == TaxonId || obs.Taxon.VernacularName == TaxonId)*/)
            .OrderByDescending(observation => observation.TimeStamp);
            //.Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();

        var taxons = await GetAllTaxonsAGAIN();
        foreach (var taxon in taxons){
            Console.WriteLine("%%%%%%%%%%%%%%%%% I AM: " + taxon.dwc_TaxonID);
            if(taxon.Children != null){
                Console.WriteLine("+++++++++++++++++NUMBER OF CHILDREN:" + taxon.Children.Count());
            } else {
                Console.WriteLine("+++++++++++++++++NUMBER OF CHILDREN: 0");
            }
        }

        var filt = FilterWrapped.__default.filterObservations(tax, result.ToArray());
        Console.WriteLine("########################################Filter fra dafny " + filt);
        Console.WriteLine(filt.Count());
        return GetObservationDTOs(filt.ToList<Observation>());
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

    public async Task<List<Taxon>> GetAllTaxonsAGAIN ()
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
        if(tax != null)
        {
            Console.WriteLine("------------------------------taxon:" + tax.VernacularName);
        } else
        {
            Console.WriteLine("TAXON IS NULL TAXON IS NULL TAXON IS NULL");
        }
        return tax;
    }

    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {

        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.dwc_TaxonID == TaxonDWC);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        if(tax != null)
        {
            Console.WriteLine("------------------------------taxon:" + tax.dwc_TaxonID);
        } else
        {
            Console.WriteLine("TAXON IS NULL TAXON IS NULL TAXON IS NULL");
        }
        return tax;
    }
}