using Bison.Core.Models;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;

namespace Bison.Infrastructure.Servies;

public interface IProposalService
{
    public Task AddProposalPost(Author author, string? text, int obId, string taxonName);
}

public class ProposalService : PostService, IProposalService
{
    private IPostRepository postRepository;
    private IProposalRepository proposalRepository;
    private List<ObservationViewModel> _obs;

    public ProposalService(IProposalRepository proposalRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.proposalRepository = proposalRepository;
        this.postRepository = postRepository;
    }

    public async Task AddProposalPost (Author author, string? text, int obId, string taxonName)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        // author = await postRepository.GetAuthorFromDatabase
        Observation observation = postRepository.ReadObservationWithID(obId);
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
}