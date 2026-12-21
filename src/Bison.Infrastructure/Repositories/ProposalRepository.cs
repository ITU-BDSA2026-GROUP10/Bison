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

    /// <summary>
    /// Adds a proposal to the database
    /// </summary>
    /// <param name="proposal">The proposal thats gonna be added</param>
    /// <returns>The postid of the added proposal</returns>
    public async Task<int> AddProposals(Proposal proposal)
    {
        proposal.Observation.Proposals?.Add(proposal);
        await _context.Posts.AddAsync(proposal);
        await _context.Proposals.AddAsync(proposal);
        await _context.SaveChangesAsync();
        return proposal.PostId; 
    } 

    /// <summary>
    /// Finds the taxon based on its dwc_TaxonID
    /// </summary>
    /// <param name="TaxonDWC">The dwc_TaxonID used to find a taxon</param>
    /// <returns>The Taxon that matches the dwc_TaxonID</returns>
    public Taxon ReadTaxFromDWCName(string TaxonDWC)
    {
        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.dwc_TaxonID == TaxonDWC);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    /// <summary>
    /// Finds a Taxon based on a Vernacular Name
    /// </summary>
    /// <param name="VernacularName">The vernacular name needed to find a specific Taxon</param>
    /// <returns>The taxon that matches the Vernacular Name</returns>
    public Taxon ReadTaxFromVernacularName(string VernacularName)
    {
        var taxonQuery = _context.Taxons
           .Where(taxon => taxon.VernacularName == VernacularName);

        var result = taxonQuery.ToList();
        var tax = result.FirstOrDefault();
        
        return tax;
    }

    /// <summary>
    /// Finds all proposals made by a certain author
    /// </summary>
    /// <param name="author">The author the proposals are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>List of ProposalDTOs made by a certain Author</returns>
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

    /// <summary>
    /// Finds all proposals with a certain id
    /// </summary>
    /// <param name="ID">The id we're using to find proposals</param>
    /// <returns>A list of all ProposalDTOs with a certain id</returns>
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

    /// <summary>
    /// This sets an Authors isDeleted value to true and their name to "DeletedUser" so these values can be used in filtering other queries
    /// </summary>
    /// <param name="author">The author the proposals are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <exception cref="Exception">Throws exception if the author doesn't exist</exception>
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

    /// <summary>
    /// Finds all proposals by an author
    /// </summary>
    /// <param name="author">The author the proposals are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of all proposalDTOs made by that author</returns>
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

    /// <summary>
    /// Transform a list of Proposal models to a DTO
    /// </summary>
    /// <param name="queryResult">The list of Proposal models</param>
    /// <returns>List of Proposal DTOs </returns>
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
                AuthorName = proposal.Author.Name,
                Text = proposal.Text,
                Taxon = t,
                TimeStamp = proposal.TimeStamp.ToString()
            });
        }

        return proposals;
    }
}