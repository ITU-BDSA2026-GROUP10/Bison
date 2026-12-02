using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface IProposalRepository
{
    public Task<int> AddProposals(Proposal proposal);
    public Taxon ReadTaxFromDWCName(string TaxonDWC);
    public Taxon ReadTaxFromVernacularName(string VernacularName);
}

public class ProposalRepositoryClass : PostRepositoryClass, IProposalRepository
{
    private readonly BisonDBContext _context;

    public ProposalRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<int> AddProposals(Proposal proposal)
    {
        proposal.Observation.Proposals?.Add(proposal);
        await _context.Posts.AddAsync(proposal);
        await _context.Proposals.AddAsync(proposal);
        await _context.SaveChangesAsync();
        return proposal.PostId; 
    } 

    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {

        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.dwc_TaxonID == TaxonDWC);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {

        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.VernacularName == VernacularName);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }
}