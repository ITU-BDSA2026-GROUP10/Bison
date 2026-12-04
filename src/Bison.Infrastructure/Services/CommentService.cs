using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;

namespace Bison.Infrastructure.Services;

public interface ICommentService
{
    public Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page);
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
    public async Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page)
    {
        page = ValidPageNumber(page);
        
        List<ObservationViewModel> comments = new List<ObservationViewModel>();
        var commentDTOs = await commentRepository.ReadCommentsWithID(obID);

        return GetObservationViewModels(commentDTOs);
    }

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
    public async Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var commentDTOs = await commentRepository.ReadCommentsByAuthor(author, page);
        return GetObservationViewModels(commentDTOs);
    }
    public async Task<List<ObservationViewModel>> GetCommentsFromObID(int id, int page)
    {
        if (id == 0) 
        {
            id = 1;
        } else if (page == 0)
        {
            page = 1;
        }
        var commentDTOs = await commentRepository.ReadCommentsWithID(id);
        return GetObservationViewModels(commentDTOs); 
    }

    public async Task DeleteCommentsByAuthor(string author, int page)
    {
        await commentRepository.DeleteCommentsByAuthor(author, page);
    }
}