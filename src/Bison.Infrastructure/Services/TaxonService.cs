

using System.ComponentModel.DataAnnotations;
using Bison.Infrastructure.Repositories; 
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

//using Filter;

namespace Bison.Infrastructure.Services;

public interface ITaxonService
{
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
    public Task<List<TaxonDTO>> GetAllTaxons ();
}

public class TaxonService : PostService, ITaxonService
{
    private ITaxonRepository taxonRepository;
    private IPostRepository postRepository;
    private IObservationRepository observationRepository;

    public TaxonService(ITaxonRepository taxonRepository, IPostRepository postRepository, IObservationRepository observationRepository) : base(postRepository)
    {
        this.taxonRepository = taxonRepository;
        this.postRepository = postRepository;
        this.observationRepository = observationRepository;
    }

    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {
        page = ValidPageNumber(page);

        var observationDTOs = await observationRepository.ReadPosts();

        List<ObservationDTO> filteredObservations = await taxonRepository.FilterByTaxon(page, id);

        return GetObservationViewModels(filteredObservations); 
    }

    public static int ValidPageNumber(int page) {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        List<TaxonDTO> taxonDTOs = await taxonRepository.GetAllTaxons();
        
        return taxonDTOs; 
    }
}
