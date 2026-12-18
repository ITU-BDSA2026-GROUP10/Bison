using Xunit;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Tests.MocksAndStubs;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Context;
using System.ComponentModel;
using FluentAssertions;

namespace Bison.Tests.RepositoryTest;

public class ObservationRepositoryTest
{ 
    private DbContextOptions<BisonDBContext> options;
    //private SqliteConnection connection;
    private IObservationRepository _observationRepository;
    private Author author1;
    private Author author2;
    private Observation observation1;
    private Observation observation2;
    private ObservationDTO observationDTO1;
    private ObservationDTO observationDTO2;
    
    public ObservationRepositoryTest()
    {
        _observationRepository = new ObservationRepositoryClass(null);

        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(connection)
            .Options;
        
        //making authors and observations:
        author1 = new Author{AuthorId = 1, Name = "real name", Email = "email@email.email", Posts = new List<Post>(), FavoritePosts = new List<int>()};
        author2 = new Author{AuthorId = 2, Name = "realer name", Email = "emailiest@email.toEverEmail", Posts = new List<Post>(), FavoritePosts = new List<int>()};

        observation1 = new Observation{PostId = 1, Author = author1, Text = "look at this beautiful bird", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED"};
        observation2 = new Observation{PostId = 2, Author = author2, Text = "bird flying:)", TimeStamp = DateTime.Now, AuthorId = author2.AuthorId, License = "UNLICENSED"};

        observationDTO1 = new ObservationDTO{PostId = observation1.PostId, AuthorName = observation1.Author.Name, Text = observation1.Text, TimeStamp = observation1.TimeStamp.ToString(), Taxon = "", License = observation1.License};
        observationDTO2 = new ObservationDTO{PostId = observation2.PostId, AuthorName = observation2.Author.Name, Text = observation2.Text, TimeStamp = observation2.TimeStamp.ToString(), Taxon = "", License = observation2.License};
    }

    private void SetUp(BisonDBContext context) {
        context.Database.EnsureCreated();

        _observationRepository = new ObservationRepositoryClass(context);

        //Act
        context.Authors.Add(author1);
        context.Authors.Add(author2);

        context.Observations.Add(observation1);
        context.Observations.Add(observation2);
        
        context.SaveChanges();
    }

    /*private void TearDown() {
        connection.Close();
    }*/

    [Fact] 
    public async Task AddFavoritesWorks() {
        //Arrange
        Author author;
        int postId = 1;
        int id;
        using (var context = new BisonDBContext(options)) {
            context.Database.EnsureCreated();

            var observationRepository = new ObservationRepositoryClass(context);
            author = new Author{AuthorId = 100, Name = "Test author", Email = "test@itu.dk", Posts = new List<Post>(), FavoritePosts = new List<int>()};
            
            //Act
            id = await observationRepository.AddFavorites(author, postId);
        }

        //Assert
        Assert.NotEmpty(author.FavoritePosts);
        Assert.True(author.FavoritePosts.Contains(postId));
        Assert.Equal(postId, id);
        //TearDown();
    }

    [Fact] 
    public async Task RemoveFavoritesWorks() {
        //Arrange
        Author author;
        int postId = 1;
        int id;
        using (var context = new BisonDBContext(options)) {
            context.Database.EnsureCreated();

            var observationRepository = new ObservationRepositoryClass(context);
            author = new Author{AuthorId = 100, Name = "Test author", Email = "test@itu.dk", Posts = new List<Post>(), FavoritePosts = new List<int>{postId}};
            
            //Act
            id = await observationRepository.RemoveFavorites(author, postId);
        }

        //Assert
        Assert.Empty(author.FavoritePosts);
        Assert.False(author.FavoritePosts.Contains(postId));
        Assert.Equal(postId, id);
        //TearDown();
    }

    [Fact]
    public async Task LoggedInUsersCanAddPosts()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        var observation = new Observation { PostId = 3, Author = author1, Text = "I had a dream last night I could fly, does that make me a bird?", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED" };
        
        //Act
        var id = await _observationRepository.AddPost(observation);

        //Assert
        Assert.Equal(observation.PostId, id);
    }

    [Fact]
    public async Task LoggedInUsersCanAddPostsAndWeCanReadIt()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        var observation = new Observation { PostId = 3, Author = author1, Text = "I had a dream last night I could fly, does that make me a bird?", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED" };
        var newObservationDTO = new ObservationDTO{PostId = observation.PostId, AuthorName = observation.Author.Name, Text = observation.Text, TimeStamp = observation.TimeStamp.ToString(), Taxon = "", License = observation.License};
        
        //Act
        var id = await _observationRepository.AddPost(observation);
        var result = await _observationRepository.ReadPostWithID(id);
        var observationDTO = result[0];

        //Assert
        Assert.Equal(observation.PostId, id);
        newObservationDTO.Should().BeEquivalentTo(observationDTO);
    }

    [Fact]
    public async Task WeCanReadPostsByAuthor()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var DTOs = await _observationRepository.ReadPostsByAuthor(author1.Name, 1);
        var DTO = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        observationDTO1.Should().BeEquivalentTo(DTO);
    }

    [Fact]
    public async Task ReadPostsByAuthorReturnsEmptyListForPageNumbersGreaterThanTheNumberOfObservationsTheyHaveWritten()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var DTOs = await _observationRepository.ReadPostsByAuthor(author1.Name, 100);

        //Assert
        Assert.Empty(DTOs);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(1)]
    public async Task ReadPostsReturnTheSamePostsForPage1AndNegativePages(int pageNumber)
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var DTOs = await _observationRepository.ReadPosts(pageNumber);
        var obDTO1 = DTOs[1];
        var obDTO2 = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        Assert.Equal(2, DTOs.Count());
        observationDTO1.Should().BeEquivalentTo(obDTO1);
        observationDTO2.Should().BeEquivalentTo(obDTO2);
    }

    [Fact]
    public async Task ReadPostsReturnsEmptyForEmptyPage()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var DTOs = await _observationRepository.ReadPosts(1000);
        
        //Assert
        Assert.Empty(DTOs);
    }

    [Fact]
    public async Task ReadPostsReturnAllPosts()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var DTOs = await _observationRepository.ReadPosts();
        var obDTO1 = DTOs[1];
        var obDTO2 = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        Assert.Equal(2, DTOs.Count());
        observationDTO1.Should().BeEquivalentTo(obDTO1);
        observationDTO2.Should().BeEquivalentTo(obDTO2);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    public async Task ReadObservationsWithIdReturnsCorrectly(int dtoIndex, int obId)
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        var observationDTOs = new List<ObservationDTO>{observationDTO1, observationDTO2};
        var expectedDTO = observationDTOs[dtoIndex];

        //Act
        var DTOs = await _observationRepository.ReadPostWithID(obId);
        var observationDTO = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        expectedDTO.Should().BeEquivalentTo(observationDTO);
    }

    [Fact]
    public async Task GetFavoritesFromAuthorReturnsEmpty()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        
        //Act
        var DTOs = await _observationRepository.ReadFavoriteObservationsFromAuthor(author1, 1);
        
        //Assert
        Assert.Empty(DTOs);
    }

    [Fact]
    public async Task GetFavoritesFromAuthorReturnsCorrectly()
    {
        //Arrange
        author1.FavoritePosts = new List<int>(){1};
        using var context = new BisonDBContext(options);
        SetUp(context);
        
        //Act
        var DTOs = await _observationRepository.ReadFavoriteObservationsFromAuthor(author1, 1);
        var observationDTO = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        observationDTO1.Should().BeEquivalentTo(observationDTO);
    }

    [Fact]
    public async Task WeCanAddAFavoritePostAndItGetsReturnedWhenWeCallGetFavoritesFromAuthor()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        
        //Act
        var likedId = await _observationRepository.AddFavorites(author1, 1);
        var DTOs = await _observationRepository.ReadFavoriteObservationsFromAuthor(author1, 1);
        var observationDTO = DTOs[0];

        //Assert
        Assert.NotEmpty(DTOs);
        observationDTO1.Should().BeEquivalentTo(observationDTO);
    }

    [Fact]
    public async Task WeCanAddAFavoritePostAndRemoveThemAgainAndWhenWeReadFavoritesItReturnsEmpty()
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        
        //Act
        var likedId = await _observationRepository.AddFavorites(author1, 1);
        var unlikedId = await _observationRepository.RemoveFavorites(author1, 1);
        var DTOs = await _observationRepository.ReadFavoriteObservationsFromAuthor(author1, 1);
        //var observationDTO = DTOs[0];

        //Assert
        Assert.Empty(DTOs);
        Assert.Equal(likedId, unlikedId);
    }
    
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    public void ReadObservationWithIdReturnsCorrectObservation(int obIndex, int obId)
    {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        var observations = new List<Observation>{observation1, observation2};
        var expectedOb = observations[obIndex];

        //Act
        var observation = _observationRepository.ReadObservationWithID(obId);
        
        //Assert
        expectedOb.Should().BeEquivalentTo(observation);
    }

    [Fact] 
    public async Task DeleteObservationsMakeObservationNotAppearInReadObservationWithID() {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        int postId = 33;
        context.Database.EnsureCreated();
        //var author = new Author{AuthorId = 99, Name = "Testing authwer", Email = "test@hotmail.dk", Posts = new List<Post>(), FavoritePosts = new List<int>()};
        var observationToDelete = new Observation{PostId = postId, Author = author1, Text = "birds are moving south", TimeStamp = DateTime.Now, License = "UNLICENSED"};
            

        //Act
        await _observationRepository.AddPost(observationToDelete);
        await _observationRepository.DeleteObservationsByAuthor(author1.Name, 1);
        var observation = _observationRepository.ReadObservationWithID(postId);
        
        //Assert
        Assert.Null(observation); 
      }

      [Fact] 
    public async Task DeleteObservationsMakeObservationNotAppearInReadPostsByAuthor() {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        int postId = 34;
        context.Database.EnsureCreated();
        var newAuthor = new Author{AuthorId = 99, Name = "Testing authwer", Email = "test@hotmail.dk", Posts = new List<Post>(), FavoritePosts = new List<int>()};
        var observationToDelete = new Observation{PostId = postId, Author = newAuthor, Text = "birds are moving south", TimeStamp = DateTime.Now, License = "UNLICENSED"};
            

        //Act
        await _observationRepository.AddPost(observationToDelete);
        await _observationRepository.DeleteObservationsByAuthor(newAuthor.Name, 1);
        var observationDTO = await _observationRepository.ReadPostsByAuthor(newAuthor.Name, 1);
        
        //Assert
        Assert.False(observationDTO.Any()); 
    }

    [Fact] 
    public async Task DeleteObservationsMakeObservationNotAppearInReadPosts() {
        //Arrange
        using var context = new BisonDBContext(options);
        SetUp(context);
        int postId = 35;
        context.Database.EnsureCreated();
        var observationToDelete = new Observation{PostId = postId, Author = author1, Text = "birds are moving south", TimeStamp = DateTime.Now, License = "UNLICENSED"};
            

        //Act
        await _observationRepository.AddPost(observationToDelete);
        await _observationRepository.DeleteObservationsByAuthor(author1.Name, 1); //should this be page 2? i dont know which page we are on in this test
        var observationDTO = await _observationRepository.ReadPosts();
        
        //Assert
        var count = 0;
        foreach (var dto in observationDTO)
        {
            if (dto.PostId == postId)
            {
                count++;
            }
        }
        Assert.True(count == 0); 
      }
}