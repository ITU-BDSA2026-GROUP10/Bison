using System;
using System.Reflection;
using Bison.Infrastructure.Servies;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Bison.Infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Bison.Tests.MocksAndStubs;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using NuGet.Common;

namespace Bison.Tests.ServiceTest;

public class ProposalServiceUnitTest
{
    private IPostRepository _postRepository;
    private IProposalRepository _proposalRepository;
    private IObservationRepository _observationRepository;
    private List<ObservationViewModel> _obs;
    private ProposalService _service;

    public void SetUp()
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
        SetUp();
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 0, Author = author, AuthorId = author.AuthorId, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 1, Author = author2, AuthorId = author2.AuthorId, Text ="Jeg har en hejrer som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop1 = new Proposal {Observation = obs1, Taxon = taxon};
        Proposal prop2 = new Proposal {Observation = obs2, Taxon = taxon};
        //act
        await _service.AddProposalPost(author, obs1.Text, obs1.PostId, taxon.VernacularName);
        await _service.AddProposalPost(author2, obs2.Text, obs2.PostId, taxon.VernacularName);
        var prop = await _service.GetProposalsFromAuthor(author.Name,0);
        //assert
        Assert.NotEmpty(prop);
        Assert.Equal(prop.Count(),1);

    }

    [Fact]
    public async Task GetProposalsById ()
    {
        //arrange
        SetUp();
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 1, Author = author, AuthorId = author.AuthorId, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 1, Author = author2, AuthorId = author2.AuthorId, Text ="Jeg har en hejrer som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon};
        Proposal prop1 = new Proposal {Observation = obs1, Taxon = taxon};
        Proposal prop2 = new Proposal {Observation = obs2, Taxon = taxon};
        // act
        await _service.AddProposalPost(author, obs1.Text, obs1.PostId, taxon.VernacularName);
        await _service.AddProposalPost(author2, obs2.Text, obs2.PostId, taxon.VernacularName);
        var prop = await _service.GetProposalsFromObID(1,0);
        // assert
        Assert.NotEmpty(prop);
        Assert.Equal(prop.Count(),2);
    }
}