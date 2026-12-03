using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Transactions;
using Bison.Core.DTOs;
using Bison.Core.Models;
using Bison.Infrastructure.Repositories;

namespace Bison.Infrastructure.Services;
public record ObservationViewModel(string Author, string Message, string Timestamp, int? PostId, Type? type, string? License, string? taxon);


public interface IObservationService
{
    public Task<List<ObservationViewModel>> GetObservations(int page);

    public Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page);
    public Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page);
    public Task<List<ObservationViewModel>> GetObservationFromID(int id, int page);
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
    public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author);
    public int AddObservationPost(Author author, string text);
    public int AddObservationPostWithPicture(Author author, string text, string license);

    public Task AddCommentPost(Author author, string text, int obID);

    public Task AddProposalPost(Author author, string? text, int obId, string taxonName);
    public Task<Author> SetAuthor(string name, string email);
    public Task AddFavorites(Author author, int id);
    public Task RemoveFavorites(Author author, int id);
    public Task<Author> GetAuthor(string name, string email);
}

public class ObservationService : IObservationService
{
    
    private IPostRepository postRepository;
    private /*readonly*/List<ObservationViewModel> _obs;

    public ObservationService(IPostRepository postRepository)
    {
        this.postRepository = postRepository;
    }

    public async Task<List<ObservationViewModel>> GetObservations(int page)
    {
        page = ValidPageNumber(page);

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await postRepository.ReadPosts(page);

        /*foreach (var DTO in observationDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp, DTO.PostID, typeof(Observation), DTO.License));
        }

        return observations;*/
        return GetObservationViewModels(observationDTOs);
    } 

    public async Task<List<ObservationViewModel>> ReadCommentsWithID(int obID, int page)
    {
        page = ValidPageNumber(page);
        
        List<ObservationViewModel> comments = new List<ObservationViewModel>();
        var commentDTOs = await postRepository.ReadCommentsWithID(obID);
        
        /*foreach (var DTO in commentDTOs)
        {
            comments.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp));
        }
        
        return comments;*/
        return GetObservationViewModels(commentDTOs);
    }

    public async Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page) 
    {
        // filter by the provided author name
        page = ValidPageNumber(page);
        var observationDTOs = await postRepository.ReadPostsByAuthor(author, page);
        return GetObservationViewModels(observationDTOs);
    }

    public async Task<List<ObservationViewModel>> GetCommentsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var commentDTOs = await postRepository.ReadCommentsByAuthor(author, page);
        return GetObservationViewModels(commentDTOs);
    }
    public async Task<List<ObservationViewModel>> GetProposalsFromAuthor(string author, int page)
    {
        page = ValidPageNumber(page);
        var proposalDTOs = await postRepository.ReadProposalsByAuthor(author, page);
        return GetObservationViewModels(proposalDTOs);
    }

    public async Task<List<ObservationViewModel>> GetObservationFromID(int id, int page)
    {

        if (id == 0) 
        {
            return await GetObservations(1); //has to include await since we're returning a task
        } else if (page == 0)
        {
            page = 1;
        }

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await postRepository.ReadPostWithID(id);
        /*foreach (var DTO in observationDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }*/
        observations = GetObservationViewModels(observationDTOs);
        
        var commentDTOs = await postRepository.ReadCommentsWithID(id);
        
        /*foreach (var DTO in commentDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Comment), null));
        }*/
        observations.AddRange(GetObservationViewModels(commentDTOs));
        var proposalDTOs = await postRepository.ReadProposalsWithID(id);
        /*foreach (var DTO in proposalDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Proposal), null));
        }*/
        observations.AddRange(GetObservationViewModels(proposalDTOs));
        return observations; 
    }

    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {

        page = ValidPageNumber(page);

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await postRepository.ReadObservationsWithTaxonId(id, page);
        /*foreach (var DTO in observationDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        
        return observations; */
        return GetObservationViewModels(observationDTOs);
    }

    public async Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author)
    {
        List<ObservationViewModel> observations = new List<ObservationViewModel>();

        //var observationDTOs = author.FavoritePosts;//await postRepository.GetFavoritesFromAuthor(author);

        var observationDTOs = await postRepository.GetFavoritesFromAuthor(author);
        /*foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        return observations;*/
        return GetObservationViewModels(observationDTOs);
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
        postRepository.AddPost(obs);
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
        postRepository.AddPost(obs);
        return postid;
    }
    public async Task AddProposalPost (Author author, string? text, int obId, string taxonName)
    {
        int postid = postRepository.GetMaxPostId() + 1;
        // author = await postRepository.GetAuthorFromDatabase
        Observation observation = postRepository.ReadObservationWithID(obId);
        //call a method that gets us a taxon or a taxon id.
        Taxon tax;
        if (taxonName.Contains(":"))
        {
            tax = postRepository.ReadTaxFromDWCName(taxonName);
        } else
        {
            tax = postRepository.ReadTaxFromVernacularName(taxonName);
        }

        Proposal p = new Proposal
        {
            Author = author,
            Observation = observation,
            Text = text,
            Taxon = tax,
            PostId = postid,
            TimeStamp = DateTime.Now
        };
        
        await postRepository.AddProposals(p);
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
        
        await postRepository.AddComments(c);
    }
    
    public async Task AddFavorites(Author author, int id)
    {
        await postRepository.AddFavorites(author, id);
    }

    public async Task RemoveFavorites(Author author, int id)
    {
        await postRepository.RemoveFavorites(author, id);
    }

    public async Task<Author> SetAuthor(string name, string email)
    {
        Author author = new Author{Name = name, Email = email};
        var result = 0;
        if (await postRepository.DoesThisAuthorExist(author))
        {
            result = await postRepository.GetAuthorIdFromAuthor(author);
        } else
        {
            result = postRepository.GetMaxAuthorId()+1;
            await postRepository.AddAuthor(author, result);
        }
        author.AuthorId = result;
        return author;
    }

    public async Task<Author> GetAuthor(string name, string email)
    {
        return await postRepository.GetAuthorFromDatabase(name, email);
    }

    public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("G", System.Globalization.DateTimeFormatInfo.InvariantInfo);
    }

    public static int ValidPageNumber(int page) 
    {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }

    public List<ObservationViewModel> GetObservationViewModels (List<ObservationDTO> observationDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License, null));
        }
        return ObservationViewModels;
    }

    public List<ObservationViewModel> GetObservationViewModels (List<CommentDTO> commentDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in commentDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Comment), null, null));
        }
        return ObservationViewModels;
    }

    public List<ObservationViewModel> GetObservationViewModels (List<ProposalDTO> commentDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in commentDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Proposal), null, DTO.Taxon));
        }
        return ObservationViewModels;
    }
}
