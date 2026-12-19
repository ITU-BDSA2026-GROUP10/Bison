using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;

namespace Bison.Infrastructure.Services;

public interface ICommentService
{
    public Task AddCommentPost(Author author, string text, int obID);
    public Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetCommentsFromObID(int id, int page);
    public Task DeleteCommentsByAuthor(string author, int page);
}

public class CommentService : PostService, ICommentService
{
    private IPostRepository postRepository;
    private ICommentRepository commentRepository;
    private IObservationRepository observationRepository;
    private List<ObservationViewModel> _obs;

    public CommentService(ICommentRepository commentRepository, IObservationRepository observationRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.postRepository = postRepository;
        this.commentRepository = commentRepository;
        this.observationRepository = observationRepository;
    }

    /// <summary>
    /// Creates a comment for an observation and calls commentRepository to add it
    /// </summary>
    /// <param name="author">The author of the comment</param>
    /// <param name="text">The text of the comment</param>
    /// <param name="obId">The Id of the observation</param>
    public async Task AddCommentPost(Author author, string text, int obId)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        Observation observation = observationRepository.ReadObservationWithID(obId);
        Comment c = new Comment
        {
            Author = author,
            Text = text,
            PostId = postid,
            Observation = observation,
            TimeStamp = DateTime.Now
        };

        await commentRepository.AddComments(c);
    }

    /// <summary>
    /// Retrieves comments for a specific author through the comment repository 
    /// <param name="author">The author of the comments</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels for the comments</returns>
    public async Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var commentDTOs = await commentRepository.ReadCommentsByAuthor(author, page);
        return GetObservationViewModels(commentDTOs);
    }

    /// <summary>
    /// Retrieves comments for a specific observation through the comment repository 
    /// </summary>
    /// <param name="id">The id of the observation</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels for the comments</returns>
    public async Task<List<ObservationViewModel>> GetCommentsFromObID(int id, int page)
    {
        if (id == 0)
        {
            id = 1;
        }
        else if (page == 0)
        {
            page = 1;
        }
        var commentDTOs = await commentRepository.ReadCommentsWithID(id);
        return GetObservationViewModels(commentDTOs);
    }

    /// <summary>
    /// Marks the comments of a specific author as deleted through the comment repository 
    /// </summary>
    /// <param name="author">The author of the comments</param>
    /// <param name="page">The page number used for pagination</param>
    public async Task DeleteCommentsByAuthor(string author, int page)
    {
        await commentRepository.DeleteCommentsByAuthor(author, page);
    }
}