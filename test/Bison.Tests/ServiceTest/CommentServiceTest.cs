using System;
using System.Reflection;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Context;
using Bison.Infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Core.DTOs;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using Bison.Tests.MocksAndStubs;

namespace Bison.Tests.ServiceTest;

public class CommentServiceUnit
{
    private IPostRepository _postRepository;
    private ICommentRepository _commentRepository;
    private IObservationRepository _observationRepository;
    private List<ObservationViewModel> _obs;
    private CommentService _service;
    public void SetUp ()
    {
        _postRepository = new FakePostRepository();
        _commentRepository = new FakeCommentRepository();
        _observationRepository = new FakeObservationRepository();
        _service = new CommentService(_commentRepository,_observationRepository,_postRepository);
    }
    [Fact]
    public async Task GetCommentsWithId ()
    {
        // arrange
        SetUp();
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Author author2 = new Author{AuthorId = 0, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "hejrer"};
        Observation obs1 = new Observation {Author = author, Taxon = taxon};
        Observation obs2 = new Observation {Author = author2};
        Comment comment1 = new Comment {Observation = obs1, Author = author};
        Comment comment2 = new Comment {Observation = obs2, Author = author2};

        var id1 = await _commentRepository.AddComments(comment1);
        var id2 = await _commentRepository.AddComments(comment2);
        //act
        var comments = await _service.ReadCommentsWithID(id1,0);
        //assert
        Assert.NotEmpty(comments);
        Assert.Equal(comments.Count(), 2);
    }

    [Fact]
    public async Task GetCommentsByAuthor ()
    {
        // arrange
        SetUp();
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Taxon taxon = new Taxon{TaxonId = 0, VernacularName = "hejrer"};
        Observation obs1 = new Observation {Author = author, Taxon = taxon};
        Observation obs2 = new Observation {Author = author};
        Comment comment1 = new Comment {Observation = obs1, Author = author};
        Comment comment2 = new Comment {Observation = obs2, Author = author};

        var id1 = await _commentRepository.AddComments(comment1);
        var id2 = await _commentRepository.AddComments(comment2);
        //act
        var comments = await _service.GetCommentsFromAuthor(author.Name,0);
        //assert
        Assert.NotEmpty(comments);
        Assert.Equal(comments.Count(),2);
    }
}