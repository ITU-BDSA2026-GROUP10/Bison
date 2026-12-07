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
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using System.Threading.Tasks;

namespace Bison.Tests.ServiceTest;

public class TaxonServiceUnitTest
{
    private ITaxonRepository _taxonRepository;
    private IPostRepository _postRepository;
    private IObservationRepository _observationRepository;
    private TaxonService _service;
    public List<ObservationViewModel> Observations { get; set; }

    public TaxonServiceUnitTest ()
    {
        _taxonRepository = new FakeTaxonRepository ();
        _postRepository = new FakePostRepository();
        _observationRepository = new FakeObservationRepository();
        _service = new TaxonService (_taxonRepository, _postRepository, _observationRepository);
        
    }

    [Fact]
    public async Task FilterByTaxonWorks ()
    {
        //arrange
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "Fiskehejrer", dwc_TaxonID = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea"};
        Taxon taxon2 = new Taxon{TaxonId = 1, VernacularName = "Skarv", dwc_TaxonID = "MSTSNM:Arter:c5f52bf9-f785-ea11-aa77-501ac539d1ea"};
        Observation obs1 = new Observation {PostId = 0, Author = author, AuthorId = author.AuthorId, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 1, Author = author2, AuthorId = author2.AuthorId, Text ="Jeg har en skarv som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon2};
        ObservationDTO dto1 = new ObservationDTO{PostID = obs1.PostId, AuthorID = obs1.AuthorId, AuthorName = obs1.Author.Name, Text = obs1.Text, TimeStamp = obs1.TimeStamp.ToString()};
        ObservationDTO dto2 = new ObservationDTO{PostID = obs2.PostId, AuthorID = obs2.AuthorId, AuthorName = obs2.Author.Name, Text = obs2.Text, TimeStamp = obs2.TimeStamp.ToString()};
        List <ObservationDTO> obs = new List<ObservationDTO>();
        obs.Add(dto1);
        obs.Add(dto2);
        await _observationRepository.AddPost(obs1);
        await _observationRepository.AddPost(obs2);
        // act
        Observations = await _service.GetObservationsFromTaxonID("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", 0);
        // assert
        Assert.NotEmpty(Observations);
        Assert.Equal(Observations.Count(), 1);

    }
    
    [Fact]
    public async Task getAllTaxons ()
    {
        // arrange
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author {AuthorId = 1, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "Fiskehejrer", dwc_TaxonID = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea"};
        Taxon taxon2 = new Taxon{TaxonId = 1, VernacularName = "Skarv", dwc_TaxonID = "MSTSNM:Arter:c5f52bf9-f785-ea11-aa77-501ac539d1ea"};
        Observation obs1 = new Observation {PostId = 0, Author = author, AuthorId = author.AuthorId, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 1, Author = author2, AuthorId = author2.AuthorId, Text ="Jeg har en skarv som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon2};
        TaxonDTO dto1 = new TaxonDTO{dwc_TaxonID = taxon.dwc_TaxonID, VernacularName = taxon.VernacularName};
        TaxonDTO dto2 = new TaxonDTO{dwc_TaxonID = taxon2.dwc_TaxonID, VernacularName = taxon2.VernacularName};
        List <TaxonDTO> taxons = new List<TaxonDTO> ();
        taxons.Add(dto1);
        taxons.Add(dto2);
        await _observationRepository.AddPost(obs1);
        await _observationRepository.AddPost(obs2);
        // act
        var result = await _service.GetAllTaxons();
        // assert
        Assert.NotEmpty(result);
        Assert.Equal(result,taxons);
        Assert.Equal(result.Count(),2);
    }
}
