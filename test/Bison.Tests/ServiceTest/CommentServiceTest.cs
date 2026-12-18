using Bison.Infrastructure.Services;
using Bison.Infrastructure.Repositories;
using Bison.Core.Models;
using Bison.Tests.MocksAndStubs;

namespace Bison.Tests.ServiceTest;

public class CommentServiceUnit
{
    private IPostRepository _postRepository;
    private ICommentRepository _commentRepository;
    private IObservationRepository _observationRepository;
    private CommentService _service;

    public CommentServiceUnit()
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
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        //Author author2 = new Author{AuthorId = 0, Name = "Tekla", Email = "dk@dk.dk"};
        Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = "", VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 1, Author = author, Text = "", Taxon = taxon, TimeStamp = DateTime.Now};
        //Observation obs2 = new Observation {PostId = 2, Author = author2, Text = "", TimeStamp = DateTime.Now};
        Comment comment1 = new Comment {PostId = 3, Observation = obs1, Author = author, Text = "", TimeStamp = DateTime.Now};
        //Comment comment2 = new Comment {PostId = 4, Observation = obs1, Author = author2, Text = "", TimeStamp = DateTime.Now};

        var id1 = await _commentRepository.AddComments(comment1);
        //var id2 = await _commentRepository.AddComments(comment2);
        //act
        var comments = await _service.GetCommentsFromObID(id1,0);
        //assert
        Assert.NotEmpty(comments);
        Assert.Equal(1, comments.Count());
    }

    [Fact]
    public async Task GetCommentsByAuthor ()
    {
        // arrange
        Author author = new Author{AuthorId = 0, Name = "Sofie", Email = "test@test.test"};
        Taxon taxon = new Taxon{TaxonId = 0, dwc_TaxonID = "", VernacularName = "hejrer"};
        Observation obs1 = new Observation {PostId = 1, Author = author, Text = "", TimeStamp = DateTime.Now, Taxon = taxon};
        Observation obs2 = new Observation {PostId = 2, Author = author, Text = "", TimeStamp = DateTime.Now};
        Comment comment1 = new Comment {PostId = 3, Observation = obs1, Text = "", TimeStamp = DateTime.Now, Author = author};
        Comment comment2 = new Comment {PostId = 4, Observation = obs2, Text = "", TimeStamp = DateTime.Now, Author = author};

        var id1 = await _commentRepository.AddComments(comment1);
        var id2 = await _commentRepository.AddComments(comment2);
        //act
        var comments = await _service.GetCommentsFromAuthor(author.Name,0);
        //assert
        Assert.NotEmpty(comments);
        Assert.Equal(2, comments.Count());
    }
}