using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

namespace Bison.Infrastructure.Services;

public interface IPostService
{
    public int ValidPageNumber(int page);
    //public int AddObservationPost(Author author, string text);
    //public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author);
    //public int AddObservationPostWithPicture(Author author, string text, string license);
    public Task<Author> SetAuthor(string name, string email);
    //public Task AddFavorites(Author author, int id);
    //public Task RemoveFavorites(Author author, int id);
    public Task<Author> GetAuthor(string name, string email);
}

public class PostService : IPostService
{
    private IPostRepository postRepository;
    private List<ObservationViewModel> _obs;
    // public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author);

    public PostService(IPostRepository postRepository) 
    {
        this.postRepository = postRepository;
    }

    public int ValidPageNumber(int page) 
    {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }

    /*public int AddObservationPost(Author author, string text)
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
    }*/

    /*public async Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author)
    {
        List<ObservationViewModel> observations = new List<ObservationViewModel>();

        //var observationDTOs = author.FavoritePosts;//await postRepository.GetFavoritesFromAuthor(author);

        var observationDTOs = await observationRepository.GetFavoritesFromAuthor(author);
        /*foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        return observations;
        return GetObservationViewModels(observationDTOs);
    }*/

    /*public int AddObservationPostWithPicture(Author author, string text, string license)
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
    }*/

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

    /*public async Task AddFavorites(Author author, int id)
    {
        await postRepository.AddFavorites(author, id);
    }

    public async Task RemoveFavorites(Author author, int id)
    {
        await postRepository.RemoveFavorites(author, id);
    }*/

    public async Task<Author> GetAuthor(string name, string email)
    {
        return await postRepository.GetAuthorFromDatabase(name, email);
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

    public List<ObservationViewModel> GetObservationViewModels (List<ProposalDTO> proposalDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in proposalDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Proposal), null, DTO.Taxon));
        }
        return ObservationViewModels;
    }
}