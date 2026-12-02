using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;

namespace Bison.Infrastructure.Services;

public interface ICommentService
{
    public Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page);
    public Task AddCommentPost(Author author, string text, int obID);
}

public class CommentService : PostService, ICommentService
{
    private IPostRepository postRepository;
    private ICommentRepository commentRepository;
    private List<ObservationViewModel> _obs;

    public CommentService(ICommentRepository commentRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.postRepository = postRepository;
        this.commentRepository = commentRepository;
    }
    public async Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page)
    {
        page = ValidPageNumber(page);
        
        List<ObservationViewModel> comments = new List<ObservationViewModel>();
        var commentDTOs = await postRepository.ReadCommentsWithID(obID);

        return GetObservationViewModels(commentDTOs);
    }

    public async Task AddCommentPost(Author author, string text, int obId)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        Observation observation = postRepository.ReadObservationWithID(obId);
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
}