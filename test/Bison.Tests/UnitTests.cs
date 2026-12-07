using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Bison.Tests.MocksAndStubs;

namespace Bison.Tests;

public class UnitTests
{
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnsPageOne(int page)
    {
        IPostRepository repository = new SinglePostRepository();
        IPostService postService = new PostService(repository);
        //Act
        int result = postService.ValidPageNumber(page);

        //Assert
        Assert.Equal(1, result);
    }


    [Fact]
    public void ValidPageNumberReturnsSamePage()
    {
        //Arrange 
        int page = 3;
        IPostRepository repository = new SinglePostRepository();
        IPostService postService = new PostService(repository);

        //Act
        int result = postService.ValidPageNumber(page);

        //Assert
        Assert.Equal(3, result);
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
} 
