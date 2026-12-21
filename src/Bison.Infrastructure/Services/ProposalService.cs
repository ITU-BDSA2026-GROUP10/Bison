using Bison.Core.Models;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;

namespace Bison.Infrastructure.Servies;

public interface IProposalService
{
    public Task AddProposalPost(Author author, string? text, int obId, string taxonName);
    public Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetProposalsFromObID(int id, int page);
    public Task DeleteProposalsByAuthor(string author, int page);
}

public class ProposalService : PostService, IProposalService
{
    private IPostRepository postRepository;
    private IProposalRepository proposalRepository;
    private IObservationRepository observationRepository;

    public ProposalService(IProposalRepository proposalRepository, IObservationRepository observationRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.proposalRepository = proposalRepository;
        this.postRepository = postRepository;
        this.observationRepository = observationRepository;
    }

    /// <summary>
    /// Creates a proposal, so the repository pattern can add it to the database
    /// </summary>
    /// <param name="author">The author of the proposal</param>
    /// <param name="text">The text of the proposal</param>
    /// <param name="obId">The id of the observation being proposed to</param>
    /// <param name="taxonName">The id of the taxon, which can either be a vernacular name or a dwc_TaxonID</param>
    public async Task AddProposalPost (Author author, string? text, int obId, string taxonName)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        Observation observation = observationRepository.ReadObservationWithID(obId);
        Taxon tax;
        if (taxonName.Contains(':'))
        {
            tax = proposalRepository.ReadTaxFromDWCName(taxonName);
        } else
        {
            tax = proposalRepository.ReadTaxFromVernacularName(taxonName);
        }

        Proposal p = new Proposal
        {
            Author = author,
            Observation = observation,
            Text = text,
            Taxon = tax,
            PostId = postid,
            TimeStamp = DateTime.Now
        };
        
        await proposalRepository.AddProposals(p);
    }

    /// <summary>
    /// Constructs a page and uses repository pattern to find proposals by author in the database
    /// </summary>
    /// <param name="author">The author of the proposals</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModel objects</returns>
    public async Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var proposalDTOs = await proposalRepository.ReadProposalsByAuthor(author, page);
        return GetObservationViewModels(proposalDTOs);
    }

    /// <summary>
    /// Uses repository pattern to find proposals made to a certain observation id
    /// </summary>
    /// <param name="id">The observation id</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A List of ObservationViewModel objects</returns>
    public async Task<List<ObservationViewModel>> GetProposalsFromObID(int id, int page)
    {
        if (id == 0) 
        {
            id = 1;
        } else if (page == 0)
        {
            page = 1;
        }
        var proposalDTOs = await proposalRepository.ReadProposalsWithID(id);
        return GetObservationViewModels(proposalDTOs);
    }

    /// <summary>
    /// Deletes proposal by an author
    /// </summary>
    /// <param name="author">The author who's getting their proposals deleted</param>
    /// <param name="page">The page number used for pagination</param>
    public async Task DeleteProposalsByAuthor(string author, int page)
    {
        await proposalRepository.DeleteProposalsByAuthor(author, page);
    }
}