using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

namespace Bison.Infrastructure.Services;

public interface IPostService
{
    public int ValidPageNumber(int page);
    public Task<Author> GetAuthor(string name, string email);
    public Task DeleteAuthor(Author author);
    public Task AnonymizeAuthor(Author author);

}

public class PostService : IPostService
{
    private IPostRepository postRepository;

    public PostService(IPostRepository postRepository) 
    {
        this.postRepository = postRepository;
    }

    /// <summary>
    /// Determines if a page number is valid.
    /// A page number has to be in the set of positive integers
    /// </summary>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>The valid page number as integer</returns>
    public int ValidPageNumber(int page) 
    {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
    
    /// <summary>
    /// Gets an author from the post repository
    /// </summary>
    /// <param name="name">The name of the requested Author</param>
    /// <param name="email">The email of the requested Author</param>
    /// <returns>The requested Author from the post repository</returns>
    public async Task<Author> GetAuthor(string name, string email)
    {
        return await postRepository.GetAuthorFromDatabase(name, email);
    }
        
    /// <summary>
    /// This takes a list of observation DTO's and transforms them into the observation viewmodels
    /// </summary>
    /// <param name="observationDTOs">A list of Observation DTO's</param>
    /// <returns>A list of the transformed DTO's as Observation viewmodels</returns>
    public List<ObservationViewModel> GetObservationViewModels (List<ObservationDTO> observationDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in observationDTOs)
        {
            if (DTO == null)
            {
                continue;
            }
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostId, typeof(Observation), DTO.License, null));
        }
        return ObservationViewModels;
    }

    /// <summary>
    /// This takes a list of Comment DTO's and transforms them into the observation viewmodels
    /// </summary>
    /// <param name="commentDTOs">A list of Comment DTO's</param>
    /// <returns>A list of the transformed DTO's as Observation viewmodels</returns>
    public List<ObservationViewModel> GetObservationViewModels (List<CommentDTO> commentDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in commentDTOs)
        {
            if (DTO == null)
            {
                continue;
            }
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostId, typeof(Comment), null, null));
        }
        return ObservationViewModels;
    }

    /// <summary>
    /// This takes a list of proposals DTO's and transforms them into the observation viewmodels
    /// </summary>
    /// <param name="proposalDTOs">A list of proposals DTO's</param>
    /// <returns>A list of the transformed DTO's as Observation viewmodels</returns>
    public List<ObservationViewModel> GetObservationViewModels (List<ProposalDTO> proposalDTOs)
    {
        var ObservationViewModels = new List<ObservationViewModel>();
        foreach(var DTO in proposalDTOs)
        {
            if (DTO == null)
            {
                continue;
            }
            ObservationViewModels.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostId, typeof(Proposal), null, DTO.Taxon));
        }
        return ObservationViewModels;
    }

    /// <summary>
    /// This takes an author and calls the delete author from the post repository to set their values,
    /// so they can be filtered out in other queries
    /// </summary>
    /// <param name="author">An Author model type</param>
    public async Task DeleteAuthor(Author author)
    {
        await postRepository.DeleteAuthor(author);
    }

    /// <summary>
    /// This takes an author and calls the anonymize author from the post repository to set their values, 
    /// so they can be filtered out in other queries
    /// </summary>
    /// <param name="author">An Author model type</param>
    public async Task AnonymizeAuthor(Author author)
    {
        await postRepository.AnonymizeAuthor(author);
    }
}