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

namespace Bison.Tests;

/*public class UnitTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnsPageOne(int page)
    {
        //Act
        int result = PostService.ValidPageNumber(page);

        //Assert
        Assert.Equal(1, result);
    }


    [Fact]
    public void ValidPageNumberReturnsSamePage()
    {
        //Arrange 
        int page = 3;

        //Act
        int result = ObservationService.ValidPageNumber(page);

        //Assert
        Assert.Equal(3, result);
    }

    [Fact]
    public async Task EmptyObservationsReturnsEmptyList()
    {
        //Arrange 
        EmptyPostRepository repository = new EmptyPostRepository();
        ObservationService service = new ObservationService(repository);

        //Act
        var result = await service.GetObservations(1);


        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task EmptyAuthorObservationsReturnsEmptyList()
    {
        //Arrange 
        EmptyPostRepository repository = new EmptyPostRepository();
        ObservationService service = new ObservationService(repository);
        string author = "Raamin";

        //Act
        var result = await service.GetObservationsFromAuthor(author, 1);


        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task AuthorObservationsReturnsCorrectData()
    {
        //Arrange 
        SinglePostRepository repository = new SinglePostRepository();
        ObservationService service = new ObservationService(repository);
        string author = "Raamin";

        //Act
        var result = await service.GetObservationsFromAuthor(author, 1);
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
        SinglePostRepository repository = new SinglePostRepository();
        ObservationService service = new ObservationService(repository);

        //Act
        var result = await service.GetObservations(1);
        var observation = result[0];

        //Assert
        Assert.Single(result);
        Assert.Equal("Raamin", observation.Author);
        Assert.Equal("I saw a penguin", observation.Message);
        Assert.Equal("10/25/26 12:00:00", observation.Timestamp);
    }
} */