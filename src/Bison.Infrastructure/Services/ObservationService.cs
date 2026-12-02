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
    public Task<List<ObservationViewModel>> GetObservationFromID(int id, int page);
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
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

       page = ValidPageNumber(page);

        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        var observationDTOs = await observationRepository.ReadPostsByAuthor(author, page);

        return GetObservationViewModels(observationDTOs);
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
        var observationDTOs = await observationRepository.ReadPostWithID(id);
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
        var observationDTOs = await observationRepository.ReadObservationsWithTaxonId(id, page);
        /*foreach (var DTO in observationDTOs)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        
        return observations; */
        return GetObservationViewModels(observationDTOs);
    }

    public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        // Unix timestamp is seconds past epoch
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("G", System.Globalization.DateTimeFormatInfo.InvariantInfo);
    }

}
