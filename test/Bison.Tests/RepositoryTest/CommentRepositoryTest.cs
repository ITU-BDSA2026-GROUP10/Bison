using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.DTOs;
using System.Net;
using Bison.Core.Models;
using System.Net.Http.Json;
using Bison.Tests.MocksAndStubs;
using Microsoft.AspNetCore.Authorization;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Threading.Tasks;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Context;
using FluentAssertions;

namespace Bison.Tests.RepositoryTest;

public class CommentRepositoryTest
{
    private DbContextOptions<BisonDBContext> options;
    private IPostRepository _postRepository;
    private ICommentRepository _commentRepository;
    private Author author1;
    private Author author2;
    private Observation observation1;
    private Observation observation2;
    private Comment comment1;
    private Comment comment2;

    public CommentRepositoryTest()
    {
        _postRepository = new PostRepositoryClass(null);
        _commentRepository = new CommentRepositoryClass(null);
        
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(connection)
            .Options;

        //making authors, observations and comments:
        author1 = new Author{AuthorId = 1, Name = "real name", Email = "email@email.email"};
        author2 = new Author{AuthorId = 2, Name = "realer name", Email = "emailiest@email.toEverEmail"};
        
        observation1 = new Observation{PostId = 1, Author = author1, Text = "look at this beautiful bird", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED"};
        observation2 = new Observation{PostId = 2, Author = author2, Text = "bird flying:)", TimeStamp = DateTime.Now, AuthorId = author2.AuthorId, License = "UNLICENSED"};
        
        comment1 = new Comment{PostId = 3, Author = author2, Text = "that is the ugliest bird I have ever seen", AuthorId = author2.AuthorId, Observation = observation1};
        comment2 = new Comment{PostId = 4, Author = author1, Text = "that is a plane", AuthorId = author1.AuthorId, Observation = observation2};
    }
    private void SetUp(BisonDBContext context)
    {
        context.Database.EnsureCreated();

        _postRepository = new PostRepositoryClass(context);
        _commentRepository = new CommentRepositoryClass(context);
        
        //Act
        context.Observations.Add(observation1);
        context.Observations.Add(observation2);
        
        context.Comments.Add(comment1);
        context.Comments.Add(comment2);

        context.SaveChanges();
    }
    
    [Fact]
    public void GetCommentDTOsConvertsCorrectlyFromComment()
    {
        //Arrange
        var TestAuthor = new Author{AuthorId = 1, Name = "NAME", Email = "EMAIL"};
        var TestObservation = new Observation{PostId = 1, Author = TestAuthor, Text = "TEXT", TimeStamp = DateTime.Now, AuthorId = TestAuthor.AuthorId, License = "LICENSED"};
        var TestComment = new Comment{PostId = 0, Author = TestAuthor, Text = "THIS IS A COMMENT!!", AuthorId = TestAuthor.AuthorId, Observation = TestObservation};
        var TestComments = new List<Comment> { TestComment };
        
        //Act
        var CommentDTOs = _commentRepository.GetCommentDTOs(TestComments);
        var CommentDTO = CommentDTOs[0];

        //Assert
        Assert.Equal(CommentDTOs.Count(), TestComments.Count());
        Assert.Equal(CommentDTO.PostId, TestComment.PostId);
        Assert.Equal(CommentDTO.AuthorName, TestComment.Author.Name);
        Assert.Equal(CommentDTO.Text, TestComment.Text);
        Assert.Equal(CommentDTO.TimeStamp, TestComment.TimeStamp.ToString());
    }

    [Fact]
    public async Task AddCommentsReturnsCorrectId()
    {
        //Arrange
        var newComment = new Comment{PostId = 5, Author = author1, Text = "idk I'd give it like a 3/10", AuthorId = author2.AuthorId, Observation = observation1};
        using var context = new BisonDBContext(options);
        SetUp(context);

        //Act
        var result = await _commentRepository.AddComments(newComment);
        
        //Assert
        Assert.Equal(newComment.PostId, result);
    }

    [Fact]
    public async Task WeCanAddCommentsAndReadTheCommentWeJustAdded()
    {
        //Arrange
        var TestObservation = new Observation{PostId = 5, Author = author1, Text = "TEXT", TimeStamp = DateTime.Now, AuthorId = author1.AuthorId, License = "LICENSED"};
        var newComment = new Comment{PostId = 6, Author = author1, Text = "idk I'd give it like a 3/10", AuthorId = author2.AuthorId, Observation = TestObservation};
        var newCommentDTO = new CommentDTO{PostId = newComment.PostId, AuthorName = newComment.Author.Name, Text = newComment.Text, TimeStamp = newComment.TimeStamp.ToString()};
        using var context = new BisonDBContext(options);
        SetUp(context);
        context.Observations.Add(TestObservation);

        //Act
        var resultId = await _commentRepository.AddComments(newComment);
        var result = await _commentRepository.ReadCommentsWithID(newComment.Observation.PostId);
        var resultComment = result[0];

        //Assert
        Assert.Equal(newComment.PostId, resultId);
        newCommentDTO.Should().BeEquivalentTo(resultComment);
    }

    [Fact]
    public async Task ReadCommentsByAuthorReturnsCorrectDTOs()
    {
        //Arrange
        var commentDTO = new CommentDTO {PostId = comment2.PostId, AuthorName = comment2.Author.Name, Text = comment2.Text, TimeStamp = comment2.TimeStamp.ToString()};
        using var context = new BisonDBContext(options);
        
        //Act
        SetUp(context);
        var resultDTOs = await _commentRepository.ReadCommentsByAuthor(author1.Name, 1);
        var resultDTO = resultDTOs[0];

        //Assert
        Assert.NotEmpty(resultDTOs);
        Assert.Equal(1, resultDTOs.Count());
        commentDTO.Should().BeEquivalentTo(resultDTO);
    }

    [Fact]
    public async Task ReadCommentsWithIDReturnsCorrectDTOs()
    {
        //Arrange
        var commentDTO = new CommentDTO {PostId = comment1.PostId, AuthorName = comment1.Author.Name, Text = comment1.Text, TimeStamp = comment1.TimeStamp.ToString()};
        using var context = new BisonDBContext(options);
        
        //Act
        SetUp(context);
        var resultDTOs = await _commentRepository.ReadCommentsWithID(1);
        var resultDTO = resultDTOs[0];

        //Assert
        Assert.NotEmpty(resultDTOs);
        Assert.Equal(1, resultDTOs.Count());
        commentDTO.Should().BeEquivalentTo(resultDTO);
    }

    [Fact]
    public async Task DeleteCommentMakesCommentNotShowUpInReadCommentsWithIdMethod()
    {
        //Arrange
        var postid = 6;
        var commentToDelete = new Comment{PostId = postid, Author = author1, Text = "I can't see resemblance...", AuthorId = author2.AuthorId, Observation = observation1};
        using var context = new BisonDBContext(options);
        SetUp(context);
        await _commentRepository.AddComments(commentToDelete);

        //Act
        await _commentRepository.DeleteCommentsByAuthor(author1.Name, 1);
        var commentDTO = await _commentRepository.ReadCommentsWithID(postid);

        //Assert
        Assert.False(commentDTO.Any());
    }

    [Fact]
    public async Task DeleteCommentMakesCommentNotShowUpInReadCommentsByAuthorMethod()
    {
        //Arrange
        var NewAuthor = new Author{AuthorId = 3, Name = "Beauty Rose", Email = "email@hotmail.com"};
        var commentToDelete = new Comment{PostId = 10, Author = NewAuthor, Text = "Please post something more relevant...", AuthorId = author2.AuthorId, Observation = observation1};
        using var context = new BisonDBContext(options);
        SetUp(context);
        await _commentRepository.AddComments(commentToDelete);

        //Act
        await _commentRepository.DeleteCommentsByAuthor(NewAuthor.Name, 1);
        var commentDTO = await _commentRepository.ReadCommentsByAuthor(NewAuthor.Name, 1);

        //Assert
        Assert.False(commentDTO.Any());
    }

}