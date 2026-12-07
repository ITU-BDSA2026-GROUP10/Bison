using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

namespace Bison.Infrastructure.Services;

public interface IPostService
{
    public int ValidPageNumber(int page);
    public Task<Author> SetAuthor(string name, string email);
    public Task<Author> GetAuthor(string name, string email);
    public Task DeleteAuthor(Author author);
    public Task AnonymizeAuthor(Author author);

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
        try
        {
            return await postRepository.GetAuthorFromDatabase(name, email);
        } catch
        {
            return null;
        }
        
    }

    public List<ObservationViewModel> GetObservationViewModels (List<ObservationDTO> observationDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            if (DTO == null)
            {
                continue;
            }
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
            if (DTO == null)
            {
                continue;
            }
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Comment), null, null));
        }
        return ObservationViewModels;
    }

    public List<ObservationViewModel> GetObservationViewModels(List<ProposalDTO> commentDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach (var DTO in commentDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            if (DTO == null)
            {
                continue;
            }
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.ObservationID, typeof(Proposal), null, DTO.Taxon));
        }
        return ObservationViewModels;
    }

    public async Task DeleteAuthor(Author author)
    {
        await postRepository.DeleteAuthor(author);
    }

    public async Task AnonymizeAuthor(Author author)
    {
        await postRepository.AnonymizeAuthor(author);
    }
}