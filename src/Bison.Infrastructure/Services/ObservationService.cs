using Bison.Core.Models;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;

namespace Bison.Infrastructure.Services;


public interface IObservationService
{
    public Task<List<ObservationViewModel>> GetObservations(int page);
    public Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetObservationFromID(int id, int page);
    public int AddObservationPost(Author author, string text);
    public int AddObservationPostWithPicture(Author author, string text, string license);
    public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page);
    public Task AddFavorites(Author author, int id);
    public Task RemoveFavorites(Author author, int id);
    public Task DeleteObservationsByAuthor(string author, int page);
}

public class ObservationService : PostService, IObservationService
{
    
    private IObservationRepository observationRepository;
    private IPostRepository postRepository;

    public ObservationService(IObservationRepository observationRepository, IPostRepository postRepository) : base(postRepository)
    {
        this.observationRepository = observationRepository;
        this.postRepository = postRepository;
    }

    /// <summary>
    /// Calls the observationRepository to receive all the posts on the given page
    /// </summary>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels for the observations</returns>
    public async Task<List<ObservationViewModel>> GetObservations(int page)
    {
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadPosts(page);
        return GetObservationViewModels(observationDTOs);
    } 

    /// <summary>
    /// Calls the observationRepository to receive all the posts on the given page from a specific author
    /// </summary>
    /// <param name="author">The author of the observations</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels for the observations</returns>
    public async Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page) 
    {
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadPostsByAuthor(author, page);

        return GetObservationViewModels(observationDTOs);
    }

    /// <summary>
    /// Calls the observationRepository to receive the post with a given id on the given page
    /// </summary>
    /// <param name="id">The id of the observation</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels for the observations</returns>
    public async Task<List<ObservationViewModel>> GetObservationFromID(int id, int page)
    {

        if (id == 0) 
        {
            return await GetObservations(1);
        } else if (page == 0)
        {
            page = 1;
        }
        var observationDTOs = await observationRepository.ReadPostWithID(id);     
        return GetObservationViewModels(observationDTOs); 
    }

    /// <summary>
    /// Converts a unix time stamp to a date time string
    /// </summary>
    /// <param name="unixTimeStamp">The timestamp to be converted</param>
    /// <returns>The converted timestamp</returns>
    public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("G", System.Globalization.DateTimeFormatInfo.InvariantInfo);
    }

    /// <summary>
    /// Creates an observation it gives as an argument to the method in the observationRepository that adds it to the database 
    /// </summary>
    /// <param name="author">The author of the observations</param>
    /// <param name="text">The text of the observation</param>
    /// <returns>The id of the added observation</returns>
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

    /// <summary>
    /// Creates an observation that includes the license for a picture of the created observation 
    /// which it gives as an argument to the method in the observationRepository that adds it to the database 
    /// </summary>
    /// <param name="author">The author of the observations</param>
    /// <param name="text">The text of the observation</param>
    /// <param name="license">The chosen license for the picture observation</param>
    /// <returns>The id of the added observation</returns>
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

    /// <summary>
    /// Calls the observationRepository method to add the id of an observation to the Author's FavoritePosts list
    /// </summary>
    /// <param name="author">The author adding a post to their favorites list</param>
    /// <param name="id">The id of the post to be added to the favorites list</param>
    public async Task AddFavorites(Author author, int id)
    {
        await observationRepository.AddFavorites(author, id);
    }

    /// <summary>
    /// Calls the observationRepository method to remove the id of an observation from the Author's FavoritePosts list
    /// </summary>
    /// <param name="author">The author removing a post from their favorites list</param>
    /// <param name="id">The id of the post to be removed from the favorites list</param>
    public async Task RemoveFavorites(Author author, int id)
    {
        await observationRepository.RemoveFavorites(author, id);
    }

    /// <summary>
    /// Calls the observationRepository method to receive the observations from an author's FavoritePosts list
    /// </summary>
    /// <param name="author">The author with favorite posts</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationViewModels representing the author's favorite posts</returns>
    public async Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page)
    {
        List<ObservationViewModel> observations = new List<ObservationViewModel>();

        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadFavoriteObservationsFromAuthor(author, page);

        return GetObservationViewModels(observationDTOs);
    }

    /// <summary>
    /// Calls the observationRepository method to delete observations by an author
    /// </summary>
    /// <param name="author">The author getting their observations deleted</param>
    /// <param name="page">The page number used for pagination</param>
    public async Task DeleteObservationsByAuthor(string author, int page)
    {
        await observationRepository.DeleteObservationsByAuthor(author, page);
    }
}
