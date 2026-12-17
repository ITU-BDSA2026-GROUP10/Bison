using Bison.Infrastructure.Servies;
using Bison.Infrastructure.Repositories;
using Bison.Core.Models;
using Bison.Tests.MocksAndStubs;

namespace Bison.Tests.ServiceTest;

public class ProposalServiceUnitTest
{
    private IPostRepository _postRepository;
    private IProposalRepository _proposalRepository;
    private IObservationRepository _observationRepository;
    private ProposalService _service;

    public ProposalServiceUnitTest()
    {
        _postRepository = new FakePostRepository();
        _proposalRepository = new FakeProposalRepository();
        _observationRepository = new FakeObservationRepository();
        _service = new ProposalService(_proposalRepository, _observationRepository, _postRepository);
    }

    [Fact]
    public async Task GetProposalsByAuthor ()
    {
        //arrange
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = "", VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 0, Author = author, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 1, Author = author2, Text ="Jeg har en hejrer som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop1 = new Proposal {PostId = 2, Author = author, Text = "", Observation = obs1, TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop2 = new Proposal {PostId = 3, Author = author2, Text = "", Observation = obs2, TimeStamp = DateTime.Now, Taxon = taxon};
        //act
        await _service.AddProposalPost(author, obs1.Text, obs1.PostId, taxon.VernacularName);
        await _service.AddProposalPost(author2, obs2.Text, obs2.PostId, taxon.VernacularName);
        var prop = await _service.GetProposalsFromAuthor(author.Name, 0);
        //assert
        Assert.NotEmpty(prop);
        Assert.Single(prop);

    }

    [Fact]
    public async Task GetProposalsById ()
    {
        //arrange
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = "", VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 1, Author = author, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 2, Author = author2, Text ="Jeg har en hejrer som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop1 = new Proposal {Author = author, PostId = 3, Observation = obs1, Text = "", TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop2 = new Proposal {Author = author2, PostId = 4, Observation = obs2, Text = "", TimeStamp = DateTime.Now, Taxon = taxon};
        // act
        await _service.AddProposalPost(author, obs1.Text, obs1.PostId, taxon.VernacularName);
        await _service.AddProposalPost(author2, obs2.Text, obs2.PostId, taxon.VernacularName);
        var prop = await _service.GetProposalsFromObID(1,0);
        // assert
        Assert.NotEmpty(prop);
        Assert.Equal(2, prop.Count());
    }
}