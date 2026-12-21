using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace Bison.Infrastructure.Repositories;

public interface IObservationRepository
{
    public Task<int> AddPost(Observation observation);
    public Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page);
    public Task<List<ObservationDTO>> ReadPosts(int page);
    public Task<List<ObservationDTO>> ReadPosts();
    public Task<List<ObservationDTO>> ReadPostWithID(int ID);
    public Task <int> AddFavorites(Author author, int id);
    public Task<int> RemoveFavorites(Author author, int id);
    public Observation ReadObservationWithID(int ID);
    public Task DeleteObservationsByAuthor(string author, int page);
    public Task<List<ObservationDTO>> ReadFavoriteObservationsFromAuthor(Author author, int page);
}

public class ObservationRepositoryClass : PostRepositoryClass, IObservationRepository
{
    private readonly BisonDBContext _context;

    public ObservationRepositoryClass(BisonDBContext context) : base(context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a post to the database
    /// </summary>
    /// <param name="obs">The observation to add</param>
    /// <returns>The postId of the added observation</returns>
    public async Task<int> AddPost (Observation obs)
    {
        await _context.Observations.AddAsync(obs);
        await _context.SaveChangesAsync();
        return obs.PostId;
    } 

    /// <summary>
    /// Queries the database to recieve posts made by a specific author on a given page
    /// </summary>
    /// <param name="author">The author the observations are from</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationDTOs for the specified author</returns>
    public async Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => (observation.Author.Name == author || observation.Author.Email == author) && observation.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetObservationDTOs(result);
    }

    /// <summary>
    /// Queries the database to recieve all posts on a specific page
    /// </summary>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationDTOs for the specified page</returns>
    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int numberOfObs = 32;
        
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        var result = await query.ToListAsync();

        return GetObservationDTOs(result);
    }

    /// <summary>
    /// Queries the database to recieve all posts
    /// </summary>
    /// <returns>A list of ObservationDTOs</returns>
    public async Task<List<ObservationDTO>> ReadPosts()
    {
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp);
        
        var result = await query.ToListAsync();
       
        return GetObservationDTOs(result);
    }

    /// <summary>
    /// Queries the database to recieve posts with a specific id
    /// </summary>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>A list of ObservationDTOs for the specified observation</returns>
    public async Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID
             && observation.IsDeleted == false);

        var result = await observationQuery.ToListAsync();
        
        return GetObservationDTOs(result);
    }

    /// <summary>
    /// Converts one Observation to an ObservationDTO
    /// </summary>
    /// <param name="obs">The observation to convert</param>
    /// <returns>The DTO representing the observation</returns>
    public ObservationDTO GetObservationsFromId(Observation obs)
    {
        if (obs == null)
        {
            return null;
        }
        string t = "";
        if (obs.Taxon != null)
        {
            if(obs.Taxon.VernacularName != null)
            {
                t = obs.Taxon.VernacularName;
            } else
            {
                t = obs.Taxon.dwc_TaxonID;
            }
        }
        var posts = new ObservationDTO
            {
                PostId = obs.PostId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                TimeStamp = obs.TimeStamp.ToString(),
                Taxon = t,
                IsDeleted = obs.IsDeleted
            };
        
        return posts;
    }

    /// <summary>
    /// Queries the database to receive the post with a specific id
    /// </summary>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>The ObservationDTO for the observation</returns>
    public async Task<ObservationDTO> ReadOnePostWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID 
            && observation.IsDeleted == false);

        var result = await observationQuery.ToListAsync();
        
        return GetObservationsFromId(result.FirstOrDefault());
    }

    /// <summary>
    /// Adds the id of an Observation to an Author's FavoritePosts list
    /// </summary>
    /// <param name="author">The author to which a new favorite post is added</param>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>The id of the observation added to the favorite list</returns>
    public async Task<int> AddFavorites(Author author, int id)
    {
        if(author.FavoritePosts == null)
        {
            author.FavoritePosts = new List<int>();
        } 
        if (!author.FavoritePosts.Contains(id))
        {
            author.FavoritePosts.Add(id);
            await _context.SaveChangesAsync();
            return id;
        }
       return id;
    }

    /// <summary>
    /// Removes the id of an Observation from an Author's FavoritePosts list
    /// </summary>
    /// <param name="author">The author to which a favorite post is removed</param>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>The id of the observation removed from the favorite list</returns>
    public async Task<int> RemoveFavorites(Author author, int id){
        if (author.FavoritePosts.Contains(id))
        {
            author.FavoritePosts.Remove(id);
            await _context.SaveChangesAsync();
            return id;
        }
       return id;
    }
    
    /// <summary>
    /// Queries the database to receive the observation with a specific id. 
    /// </summary>
    /// <param name="ID">The ID of the observation</param>
    /// <returns>The received observation</returns>
    public Observation ReadObservationWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID
            && observation.IsDeleted == false);

        var result = observationQuery.ToList();
        var obs = result.FirstOrDefault();

        return obs;
    }

    /// <summary>
    /// Sets an author's post to "IsDeleted" which makes them not show up when other methods query the database 
    /// </summary>
    /// <param name="author">The author getting their posts deleted</param>
    /// <param name="page">The page number used for pagination</param>
    public async Task DeleteObservationsByAuthor(string author, int page)
    {
        var observations = await ReadPostsByAuthor(author, page);
        
        foreach (var ob in observations)
        {
            var obid = ob.PostId;
            var obs = await _context.Posts.FindAsync(obid);
            if (obs is null) {
                throw new Exception("Unable to find the observation");
            }
            obs.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Queries the database to receive the observations an author has added to their FavoritePosts list
    /// </summary>
    /// <param name="author">The author with favorite posts</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>A list of ObservationDTOs representing the author's favorite posts</returns>
    public async Task<List<ObservationDTO>> ReadFavoriteObservationsFromAuthor(Author author, int page) {
        int numberOfObs = 32;

        var query = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => author.FavoritePosts.Contains(observation.PostId) && observation.IsDeleted != true)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = query.ToList();
        return GetObservationDTOs(result);
    }
}