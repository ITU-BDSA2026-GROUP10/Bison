using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Transactions;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;

namespace Bison.Infrastructure.Services;


public interface IObservationService
{
    public Task<List<ObservationViewModel>> GetObservations(int page);
    public Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page);
    //public Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page);
    //public Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetObservationFromID(int id, int page);
    //public Task<List<ObservationViewModel>> GetCommentsFromObID(int id, int page);
    //public Task<List<ObservationViewModel>> GetProposalsFromObID(int id, int page);
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
    public int AddObservationPost(Author author, string text);
    public int AddObservationPostWithPicture(Author author, string text, string license);
    public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page);
    public Task AddFavorites(Author author, int id);
    public Task RemoveFavorites(Author author, int id);
}

public class ObservationService : PostService, IObservationService
{
    
    private IObservationRepository observationRepository;
    private IPostRepository postRepository;
    private List<ObservationViewModel> _obs;

    public ObservationService(IObservationRepository observationRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.observationRepository = observationRepository;
        this.postRepository = postRepository;
    }

    public async Task<List<ObservationViewModel>> GetObservations(int page)
    {
        page = ValidPageNumber(page);

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await observationRepository.ReadPosts(page);

        return GetObservationViewModels(observationDTOs);
    } 

    public async Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page) 
    {
        // filter by the provided author name
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadPostsByAuthor(author, page);

        return GetObservationViewModels(observationDTOs);
    }

    /*public async Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var commentDTOs = await postRepository.ReadCommentsByAuthor(author, page);
        return GetObservationViewModels(commentDTOs);
    }*/
    /*public async Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var proposalDTOs = await proposalRepository.ReadProposalsByAuthor(author, page);
        return GetObservationViewModels(proposalDTOs);
    }*/

    public async Task<List<ObservationViewModel>> GetObservationFromID(int id, int page)
    {

        if (id == 0) 
        {
            return await GetObservations(1); //has to include await since we're returning a task
        } else if (page == 0)
        {
            page = 1;
        }
        var observationDTOs = await observationRepository.ReadPostWithID(id);     
        return GetObservationViewModels(observationDTOs); 
         /*List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await observationRepository.ReadPostWithID(id);
        
        observations = GetObservationViewModels(observationDTOs);*/
    }

        
    /*public async Task<List<ObservationViewModel>> GetCommentsFromObID(int id, int page)
    {
        if (id == 0) 
        {
            return await GetObservations(1); //has to include await since we're returning a task
        } else if (page == 0)
        {
            page = 1;
        }
        var commentDTOs = await postRepository.ReadCommentsWithID(id);
        return GetObservationViewModels(commentDTOs); 
    }*/

    /*public async Task<List<ObservationViewModel>> GetProposalsFromObID(int id, int page)
    {

        if (id == 0) 
        {
            return await GetObservations(1); //has to include await since we're returning a task
        } else if (page == 0)
        {
            page = 1;
        }
        var proposalDTOs = await postRepository.ReadProposalsWithID(id);
        return GetObservationViewModels(proposalDTOs);
    }*/

    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {

        page = ValidPageNumber(page);

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await observationRepository.ReadObservationsWithTaxonId(id, page);
        
        return GetObservationViewModels(observationDTOs);
    }

    public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("G", System.Globalization.DateTimeFormatInfo.InvariantInfo);
    }
    public int AddObservationPost(Author author, string text)
    {
        int postid = postRepository.GetMaxPostId() + 1;

        Observation obs = new Observation
        {
            Author = author,
            Text = text,
            PostId = postid,
            TimeStamp = DateTime.Now
        };
        observationRepository.AddPost(obs);
        return postid;
    }
    public int AddObservationPostWithPicture(Author author, string text, string license)
    {
        int postid = postRepository.GetMaxPostId() + 1;

        Observation obs = new Observation
        {
            Author = author,
            Text = text,
            PostId = postid,
            TimeStamp = DateTime.Now,
            License = license
        };
        observationRepository.AddPost(obs);
        return postid;
    }

    public async Task AddFavorites(Author author, int id)
    {
        await observationRepository.AddFavorites(author, id);
    }

    public async Task RemoveFavorites(Author author, int id)
    {
        await observationRepository.RemoveFavorites(author, id);
    }
    public async Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page)
    {
        List<ObservationViewModel> observations = new List<ObservationViewModel>();

        //var observationDTOs = author.FavoritePosts;//await postRepository.GetFavoritesFromAuthor(author);

        //var observationDTOs = await observationRepository.GetFavoritesFromAuthor(author);
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadFavoriteObservationsFromAuthor(author, page);
        /*foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        return observations;*/
        return GetObservationViewModels(observationDTOs);
    }
}
