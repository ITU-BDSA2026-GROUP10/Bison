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
using System.Net;
using FluentAssertions;

namespace Bison.Tests.ServiceTest;

public class TaxonServiceTest
{
    private ITaxonRepository _taxonRepository;
    private IPostRepository _postRepository;
    private IObservationRepository _observationRepository;
    private TaxonService _service;
    public List<ObservationViewModel> Observations { get; set; }
    private Author author;
    private Author author2;
    private Taxon taxon;
    private Taxon taxon2;
    private Observation obs1;
    private Observation obs2;

    public TaxonServiceTest ()
    {
        _taxonRepository = new FakeTaxonRepository ();
        _postRepository = new FakePostRepository();
        _observationRepository = new FakeObservationRepository();
        _service = new TaxonService (_taxonRepository, _postRepository, _observationRepository);

        author = new Author{AuthorId = 1, Name = "Sofie", Email = "test@test.test"};
        author2 = new Author {AuthorId = 2, Name = "Tekla", Email = "dk@dk.dk"};
        taxon = new Taxon{TaxonId = 1, VernacularName = "Fiskehejrer", dwc_TaxonID = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea"};
        taxon2 = new Taxon{TaxonId = 2, VernacularName = "Skarv", dwc_TaxonID = "MSTSNM:Arter:c5f52bf9-f785-ea11-aa77-501ac539d1ea"};
        obs1 = new Observation {PostId = 10, Author = author, AuthorId = author.AuthorId, Text = "Det her er nok den sejeste hejrer jeg nogensinde har set", TimeStamp = DateTime.Now, Taxon = taxon};
        obs2 = new Observation {PostId = 11, Author = author2, AuthorId = author2.AuthorId, Text ="Jeg har en skarv som kæledyr", TimeStamp = DateTime.Now, Taxon = taxon2};
    }

    private void SetUp(BisonDBContext context)
    {
        context.Database.EnsureCreated();

        _postRepository = new PostRepositoryClass(context);
        _taxonRepository = new TaxonRepositoryClass(context);
        _observationRepository = new ObservationRepositoryClass(context);
        _service = new TaxonService (_taxonRepository, _postRepository, _observationRepository);
        
        //Act
        context.Taxons.Add(taxon);
        context.Taxons.Add(taxon2);

        context.Observations.Add(obs1);
        context.Observations.Add(obs2);
        
        context.SaveChanges();
    }

    [Fact]
    public async Task FilterByTaxonWorks ()
    {
        //arrange
        var obViewModel = new ObservationViewModel(obs1.Author.Name, obs1.Text, obs1.TimeStamp.ToString(), obs1.PostId, typeof(Observation), obs1.License, null);
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(connection)
            .Options;

        using (var context = new BisonDBContext(options))
        {
            SetUp(context);
            
            // act
            Observations = await _service.GetObservationsFromTaxonID("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", 0);
            // assert
            Assert.NotEmpty(Observations);
            Assert.Equal(1, Observations.Count());
            Assert.Equal(obViewModel, Observations[0]);
        }
    }
    
    [Fact]
    public async Task getAllTaxons ()
    {
        // arrange
        TaxonDTO dto1 = new TaxonDTO{dwc_TaxonID = taxon.dwc_TaxonID, VernacularName = taxon.VernacularName};
        TaxonDTO dto2 = new TaxonDTO{dwc_TaxonID = taxon2.dwc_TaxonID, VernacularName = taxon2.VernacularName};
        
        var obViewModel = new ObservationViewModel(obs1.Author.Name, obs1.Text, obs1.TimeStamp.ToString(), obs1.PostId, typeof(Observation), obs1.License, null);
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(connection)
            .Options;
        
        using (var context = new BisonDBContext(options))
        {
            SetUp(context);
            // act
            var result = await _service.GetAllTaxons();

            // assert
            Assert.NotEmpty(result);
            Assert.Equal(2, result.Count());
            dto1.Should().BeEquivalentTo(result[0]);
            dto2.Should().BeEquivalentTo(result[1]);
        }
    }
}
