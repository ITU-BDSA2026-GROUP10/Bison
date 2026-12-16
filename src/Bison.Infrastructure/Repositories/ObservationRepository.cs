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
    public Task<List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page);
    public Task<List<ObservationDTO>> ReadPostWithID(int ID);
    public Task <int> AddFavorites(Author author, int id);
    public Task<int> RemoveFavorites(Author author, int id);
    public Task<List<ObservationDTO>> GetFavoritesFromAuthor(Author author);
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

    public async Task<int> AddPost (Observation obs)
    {
        var auth = obs.Author;
        if (await DoesThisAuthorExist(auth))
        {
            auth = await GetAuthorFromDatabase(auth.Name, auth.Email);
        }
        await _context.Observations.AddAsync(obs);
       //_context.Add(post);
        await _context.SaveChangesAsync();
        return obs.PostId;
    } 
    public async Task<List<ObservationDTO>> ReadPostsByAuthor(string author, int page)
    {
        int numberOfObs = 32;

        var query = _context.Observations
            .Include(observation => observation.Author) //maybe this needs to be changed idk
            .Where(observation => (observation.Author.Name == author || observation.Author.Email == author) && observation.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);

        var result = await query.ToListAsync();

        return GetObservationDTOs(result);
    }

    public async Task<List<ObservationDTO>> ReadPosts(int page)
    {
        int numberOfObs = 32;
        
        // Define the query - with our setup, EF Core translates this to an SQLite query in the background
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .Where(obs => obs.IsDeleted == false)
            .OrderByDescending(observation => observation.TimeStamp)
            .Skip((page-1) * numberOfObs).Take(numberOfObs);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();

        //Should NOT be placed here, only to check if it works
        //FilterWrapped.__default.filterObservations(new Taxon{TaxonId = 26, dwc_TaxonID = "MSTSNM:Arter:c28811f4-f785-ea11-aa77-501ac539d1ea", VernacularName = "Fiskehejre"}, result.ToArray());
        return GetObservationDTOs(result);
    }

    public async Task<List<ObservationDTO>> ReadPosts()
    {
        var query = _context.Observations
            .Include(obs => obs.Author)
            .Include(obs => obs.Taxon)
            .OrderByDescending(observation => observation.TimeStamp);
        
        // Execute the query and store the results
        var result = await query.ToListAsync();
       
        return GetObservationDTOs(result);
    }

    public async Task <List<ObservationDTO>> ReadObservationsWithTaxonId(string id, int page/*, List<Observation> observations*/) 
    {
        //var observationsList = new List <ObservationDTO>();
        
        var observationQuery = _context.Observations
        .Include(observation => observation.Author)
        .Where(observation => observation.Taxon.dwc_TaxonID == id
        && observation.IsDeleted == false);
        var result = await observationQuery.ToListAsync();

        return GetObservationDTOs(result);
    }

    public async Task<List<ObservationDTO>> ReadPostWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID
             && observation.IsDeleted == false);

        var result = await observationQuery.ToListAsync();
        
        return GetObservationDTOs(result);
    }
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
                PostID = obs.PostId,
                AuthorID = obs.Author.AuthorId,
                AuthorName = obs.Author.Name,
                Text = obs.Text,
                TimeStamp = obs.TimeStamp.ToString(),
                Taxon = t,
                IsDeleted = obs.IsDeleted
            };
        
        return posts;
    }
    public async Task<ObservationDTO> ReadOnePostWithID(int ID)
    {
        var observationQuery = _context.Observations
            .Include(observation => observation.Author)
            .Where(observation => observation.PostId == ID 
            && observation.IsDeleted == false);

        var result = await observationQuery.ToListAsync();
        
        return GetObservationsFromId(result.FirstOrDefault());
    }
    public async Task<List<ObservationDTO>> GetFavoritesFromAuthor(Author author)
    {
        List<ObservationDTO> observationDTOs = new List<ObservationDTO>();
        if (author.FavoritePosts == null)
        {
            author.FavoritePosts = new List<int>();
        }
        if (author.FavoritePosts.Any())
        {
            var ids = author.FavoritePosts;
            foreach (var id in ids)
            {
                var post = await ReadOnePostWithID(id);
                
                observationDTOs.Add(post);
            }
        }
        return observationDTOs;
    }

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

    public async Task<int> RemoveFavorites(Author author, int id){
        if (author.FavoritePosts.Contains(id))
        {
            author.FavoritePosts.Remove(id);
            await _context.SaveChangesAsync();
            return id;
        }
       return id;
    }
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

    public async Task DeleteObservationsByAuthor(string author, int page)
    {
        var observations = await ReadPostsByAuthor(author, page);
        
        foreach (var ob in observations)
        {
            var obid = ob.PostID;
            var obs = await _context.Posts.FindAsync(obid);
            if (obs is null) {
                throw new Exception("Unable to find the observation");
            }
            obs.IsDeleted = true;
        }

        await _context.SaveChangesAsync();
    }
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