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

namespace Bison.Tests.RepositoryTest;

public class ObservationRepositoryUnitTest
{ 
    private DbContextOptions<BisonDBContext> options;
    private SqliteConnection connection;
    
    private void SetUp() {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        options = new DbContextOptionsBuilder<BisonDBContext>()
        .UseSqlite(connection)
        .Options;
    }

    private void TearDown() {
        connection.Close();
    }
    [Fact] 
    public async Task AddFavoritesWorks() {
        //Arrange
        SetUp();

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
        TearDown();
    }

    [Fact] 
    public async Task RemoveFavoritesWorks() {
        //Arrange
        SetUp();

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
        TearDown();
    }

    [Fact] 
    public async Task DeleteObservations() {
        //Arrange
        SetUp();

        Author author;
        int postId = 2;
        Observation observation;
        //int id;
        using (var context = new BisonDBContext(options)) {
            context.Database.EnsureCreated();

            var observationRepository = new ObservationRepositoryClass(context);
            author = new Author{AuthorId = 99, Name = "Testing authwer", Email = "test@hotmail.dk", Posts = new List<Post>(), FavoritePosts = new List<int>()};
            var observationToDelete = new Observation{PostId = postId, Author = author, Text = "birds are moving south", TimeStamp = DateTime.Now, License = "UNLICENSED"};
            

            //Act
            await observationRepository.AddPost(observationToDelete);
            await observationRepository.DeleteObservationsByAuthor(author.Name, 1);
            observation = observationRepository.ReadObservationWithID(postId);
        }

        Assert.Null(observation); 
      }
}