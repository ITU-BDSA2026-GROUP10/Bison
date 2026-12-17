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

public class ObservationRepositoryTest
{ 
    private DbContextOptions<BisonDBContext> options;
    private SqliteConnection connection;
    private IObservationRepository _observationRepository;
    private Author author1;
    private Author author2;
    private Observation observation1;
    private Observation observation2;
    
    public ObservationRepositoryTest()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        options = new DbContextOptionsBuilder<BisonDBContext>()
        .UseSqlite()
        .Options;

        //making authors and observations:
        author1 = new Author{AuthorId = 1, Name = "real name", Email = "email@email.email"};
        author2 = new Author{AuthorId = 2, Name = "realer name", Email = "emailiest@email.toEverEmail"};

        observation1 = new Observation{PostId = 1, Author = author1, Text = "look at this beautiful bird", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED"};
        observation2 = new Observation{PostId = 2, Author = author2, Text = "bird flying:)", TimeStamp = DateTime.Now, AuthorId = author2.AuthorId, License = "UNLICENSED"};
    }

    private void SetUp(BisonDBContext context) {
        context.Database.EnsureCreated();

        _observationRepository = new ObservationRepositoryClass(context);

        //Act
        var authors = new List<Author>(){author1, author2};
        //context.Authors.AddRange(authors);
        //context.Authors.Add(author2);

        context.Observations.Add(observation1);
        context.Observations.Add(observation2);
        
        context.SaveChanges();
    }

    private void TearDown() {
        connection.Close();
    }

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
        TearDown();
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
        TearDown();
    }

    /*[Fact]
    public async Task LoggedInUsersCanAddPosts()
    {
        using var context = new BisonDBContext(options);
        SetUp(context);
        
        observation1 = new Observation{PostId = 1, Author = author1, Text = "I had a dream last night I could fly, does that make me a bird?", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED"};
        var id = await _observationRepository.AddPost(observation1);

        Assert.Equal(observation1.PostId, id);
    }*/
}