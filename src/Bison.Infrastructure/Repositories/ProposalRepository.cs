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
    public Task<List<ProposalDTO>> ReadProposalsWithID(int ID);
    public Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int page);
    public Task DeleteProposalsByAuthor(string author, int page);
    public List<ProposalDTO> GetProposalDTOs(List<Proposal> queryResult);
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
    public async Task<List<ProposalDTO>> ReadProposalsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Proposals
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.Taxon)
            .Where(proposal => (proposal.Author.Name == author || proposal.Author.Email == author) 
            && proposal.IsDeleted == false)
            .OrderByDescending(proposal => proposal.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetProposalDTOs(result);
    }
     public async Task<List<ProposalDTO>> ReadProposalsWithID(int ID)
    {
        var proposalQuery = _context.Proposals
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.Taxon)
            .Where(proposal => proposal.Observation.PostId == ID 
            && proposal.IsDeleted == false);
        var result = await proposalQuery.ToListAsync();

        return GetProposalDTOs(result);
    }
    public async Task DeleteProposalsByAuthor(string author, int page)
    {
        var proposals = await GetProposalsByAuthor(author, page);
        
        foreach (var proposal in proposals)
        {
            var proposalid = proposal.PostId;
            var p = await _context.Posts.FindAsync(proposalid);
            if (p is null) {
                throw new Exception("Unable to find the proposal");
            }
            p.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<List<Proposal>> GetProposalsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Proposals
            .Include(proposal => proposal.Author)
            .Include(proposal => proposal.Taxon)
            .Where(proposal => (proposal.Author.Name == author || proposal.Author.Email == author) 
            && proposal.IsDeleted != true)
            .OrderByDescending(proposal => proposal.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return result;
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
            } else
            {
                t = proposal.Taxon.VernacularName;
            }
            proposals.Add(new ProposalDTO
            {
                PostId = proposal.PostId,
                AuthorName = proposal.Author.Name,
                Text = proposal.Text,
                Taxon = t,
                TimeStamp = proposal.TimeStamp.ToString()
            });
        }

        return proposals;
    }
}