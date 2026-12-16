

/*using System.ComponentModel.DataAnnotations;
using Bison.Infrastructure.Repositories; 
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

using FilterWrapped;
using Bison.Infrastructure.Services;

namespace Bison.Infrastructure.Filter;

public interface IFilterService
{
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
    public void filteredObservations(List<Observation> observations);
    public Task<List<TaxonDTO>> GetAllTaxons ();
}

public class FilterService : PostService
{
    private ITaxonRepository taxonRepository;
    private IPostRepository postRepository;
    private IObservationRepository observationRepository;

    public FilterService(ITaxonRepository taxonRepository, IPostRepository postRepository, IObservationRepository observationRepository) : base(postRepository)
    {
        this.taxonRepository = taxonRepository;
        this.postRepository = postRepository;
        this.observationRepository = observationRepository;
    }

    public List<ObservationDTO> Filter1(string id, List<ObservationDTO> observations){
        List <ObservationDTO> filteredObservations = new List<ObservationDTO>();
        foreach(var ob in observations){
            if(ob.Taxon != null)
            {
                if(ob.Taxon.dwc_TaxonID.Equals(id)) {
                    filteredObservations.Add(ob);
                } else {
                    if(ob.Taxon.Children != null)
                    {
                        foreach (var child in ob.Taxon.Children){
                            if(child.dwc_TaxonID.Equals(id)){
                                filteredObservations.Add(ob);
                            }
                        }
                    }
                    
                }
            }
            
        }
        return filteredObservations;
    }


    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {
        page = ValidPageNumber(page);

        var observationDTOs = await observationRepository.ReadPosts();

        List<ObservationDTO> filteredObservations = Filter1(id, observationDTOs);
        /*List<ObservationViewModel> observations = new List<ObservationViewModel>();
        //var observationDTOs = await postRepository.ReadObservationsWithTaxonId(id, page);
        foreach (var DTO in filteredObservations)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License, null));
        }*/
        
        /*return GetObservationViewModels(filteredObservations); 
    }

    public static int ValidPageNumber(int page) {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
    public static void filteredObservations(List<Observation> observations)
    {
        Filter.__default.FilterWrapped(observations);
    }

    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        List<TaxonDTO> taxonDTOs = await taxonRepository.GetAllTaxons();
        
        return taxonDTOs; 
    }
}*/
