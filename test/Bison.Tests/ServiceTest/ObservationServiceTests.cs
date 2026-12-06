using Microsoft.AspNetCore.Mvc.Testing;
//using Microsoft.VisualStudio.TestPlatform.TestHost;
//using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using System.Net;
using Bison.Core.Models;
using System.Net.Http.Json;
using Bison.Tests.MocksAndStubs;
using Microsoft.AspNetCore.Authorization;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Context;

namespace Bison.Tests.ServiceTest;
public class ObservationServiceTests : IClassFixture<CustomWebApplicationFactory<Program>>
{

    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ObservationServiceTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        
    }
    IPostRepository postRepository;
    IObservationRepository observationRepository;
    IObservationService observationService;
    public void SetUp()
    {
        postRepository = new SinglePostRepository();
        observationRepository = new SingleObservationRepository();
        observationService = new ObservationService(observationRepository, postRepository);
    }
    
    [Fact] 
    public async void GetObservationFromIDReturnsCorrectData()
    {
        //Arrange
        SetUp();

        //Act
        var result = await observationService.GetObservationFromID(1, 1);
        var observation = result[0];
        //Assert
        Assert.Single(result);
        Assert.Equal("Test Name", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
    }

    [Fact]
    public async Task EmptyObservationsReturnsEmptyList()
    {
        //Arrange 
        IPostRepository repository = new EmptyPostRepository();
        IObservationRepository observationRepository = new EmptyObservationRepository();
        ObservationService observationService = new ObservationService(observationRepository, repository);

        //Act
        var result = await observationService.GetObservations(1);

        //Assert
        Assert.Empty(result);
    }
    
    [Fact]
    public async Task EmptyAuthorObservationsReturnsEmptyList()
    {
        //Arrange 
        IPostRepository repository = new EmptyPostRepository();
        IObservationRepository observationRepository = new EmptyObservationRepository();
        ObservationService observationService = new ObservationService(observationRepository, repository);
        string author = "Raamin";

        //Act
        var result = await observationService.GetObservationsFromAuthor(author, 1);


        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AuthorObservationsReturnsCorrectData()
    {
        //Arrange 
        IPostRepository repository = new SinglePostRepository();
        IObservationRepository observationRepository = new SingleObservationRepository();
        PostService service = new PostService(repository);
        ObservationService observationService = new ObservationService(observationRepository, repository);
        
        //SinglePostRepository repository = new SinglePostRepository();
        //ObservationService service = new ObservationService(repository);
        string author = "Raamin";

        //Act
        var result = await observationService.GetObservationsFromAuthor(author, 1);
        var observation = result[0];

        //Assert
        Assert.NotEmpty(result);
        Assert.Equal("Raamin", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
        Assert.Equal("10/25/26 12:00:00", observation.Timestamp);
    }

    [Fact]
    public async Task GetObservationReturnsCorrectData()
    {
        //Arrange 
        IPostRepository repository = new SinglePostRepository();
        IObservationRepository observationRepository = new SingleObservationRepository();
        PostService service = new PostService(repository);
        ObservationService observationService = new ObservationService(observationRepository, repository);

        //Act
        var result = await observationService.GetObservations(1);
        var observation = result[0];

        //Assert
        Assert.Single(result);
        Assert.Equal("Raamin", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
        Assert.Equal("10/25/26 12:00:00", observation.Timestamp);
    }


    /*For structure of the test see p. 909 in book*/
    [Fact] 
    public async void CanAddAndGetObservations()
    {

        //Arrange
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>()
        .UseSqlite(connection)
        .Options;

        using (var context = new BisonDBContext(options))
        {
            context.Database.EnsureCreated();

            postRepository = new PostRepositoryClass(context);
            observationRepository = new ObservationRepositoryClass(context);            
            var service = new ObservationService(observationRepository, postRepository);

            var author = new Author{AuthorId = 100, Name = "Test author", Email = "Test@itu.dk"};
            var text = "Test observation";

            var observation = new Observation{
                Author = author, 
                Text = text};

            //Act
            context.Observations.Add(observation);
            context.Posts.Add(observation);
            service.AddObservationPost(author, text);
            context.SaveChanges();

            var result = await service.GetObservations(1);
            var firstObservation = result[0];

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Test author", firstObservation.Author);
            Assert.Equal("Test observation", firstObservation.Message);
        }
    }

    [Fact]
    public async Task CanAddAndGetFavoritePosts()
    {
        //Arrange
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>()
        .UseSqlite(connection)
        .Options;

        using (var context = new BisonDBContext(options))
        {
            context.Database.EnsureCreated();

            postRepository = new PostRepositoryClass(context);
            observationRepository = new ObservationRepositoryClass(context);            
            var service = new ObservationService(observationRepository, postRepository);

            var author = new Author{AuthorId = 100, Name = "Test author", Email = "Test@itu.dk"};
            var text = "Test observation";

            var observation = new Observation{
                Author = author, 
                Text = text};

            //Act
            context.Observations.Add(observation);
            context.Posts.Add(observation);
            service.AddObservationPost(author, text);
            await service.AddFavorites(author, 1);
            context.SaveChanges();

            var result = await service.GetFavoritesFromAuthor(author);
            var firstObservation = result[0];

            //Assert
            Assert.NotNull(result);
            Assert.Equal("Test author", firstObservation.Author);
            Assert.Equal("Test observation", firstObservation.Message);
        }   
    }

    /*I think this test fails because when we add a post we don't take the taxon id 
    [Fact] 
    public async Task GetObservationsFromTaxonIDReturnsCorrectData()
    {
        
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<BisonDBContext>()
        .UseSqlite(connection)
        .Options;

        using (var context = new BisonDBContext(options))
        {
            context.Database.EnsureCreated();

            postRepository = new PostRepositoryClass(context);
            observationRepository = new ObservationRepositoryClass(context);            
            var service = new ObservationService(observationRepository, postRepository);

            var author = new Author{AuthorId = 100, Name = "Test author", Email = "Test@itu.dk"};
            var text = "Test observation";
            var taxon = new Taxon{TaxonId = 26, dwc_TaxonID = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", VernacularName = "Fiskehejre"};
            var observationWithTaxon = new Observation{
                Author = author, 
                Text = text, 
                Taxon = taxon};

            //Act
            context.Observations.Add(observationWithTaxon);
            context.Posts.Add(observationWithTaxon);
            service.AddObservationPost(author, text);
            context.SaveChanges();

            var results = await service.GetObservationsFromTaxonID("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", 1);
            var firstObservation = results[0];

            //Assert
            Assert.NotNull(results);
            Assert.Equal("Test author", firstObservation.Author);
            Assert.Equal("Test observation", firstObservation.Message);
            Assert.Equal("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", firstObservation.taxon);
        }
    }*/
}