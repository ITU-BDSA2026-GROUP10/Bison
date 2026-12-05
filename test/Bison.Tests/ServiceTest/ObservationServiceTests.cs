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
    /* fails because the method in singleobservationrepository tries to query 
        the in memory database but it doesn't know _context
    [Fact] 
    public async Task GetObservationsFromTaxonIDReturnsCorrectData()
    {
        //Arrange
        SetUp();

        //Act
        var result = await observationService.GetObservationsFromTaxonID("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", 1);
        var observation = result[0];

        //Assert
        Assert.Equal("MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", observation.taxon);
    }*/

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
}