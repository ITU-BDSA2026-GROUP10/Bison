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
    private List<ObservationViewModel> _obs;

    public ProposalService(IProposalRepository proposalRepository, IObservationRepository observationRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.proposalRepository = proposalRepository;
        this.postRepository = postRepository;
        this.observationRepository = observationRepository;
    }

    public async Task AddProposalPost (Author author, string? text, int obId, string taxonName)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        // author = await postRepository.GetAuthorFromDatabase
        Observation observation = observationRepository.ReadObservationWithID(obId);
        //call a method that gets us a taxon or a taxon id.
        Taxon tax;
        if (taxonName.Contains(":"))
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
    public async Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var proposalDTOs = await proposalRepository.ReadProposalsByAuthor(author, page);
        return GetObservationViewModels(proposalDTOs);
    }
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

    public async Task DeleteProposalsByAuthor(string author, int page)
    {
        await proposalRepository.DeleteProposalsByAuthor(author, page);
    }

}