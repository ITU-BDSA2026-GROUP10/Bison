
using Bison.Infrastructure.Repositories; 
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Bison.Core.DTOs;

namespace Bison.Infrastructure.Services;

public interface ITaxonService
{
    public Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page);
    public Task<List<TaxonDTO>> GetAllTaxons ();
    public Task AddTaxonToObservation(int id, string taxon);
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

    /// <summary>
    /// Calls the taxon repository and receives all posts of a certain taxon or a subtaxon
    /// </summary>
    /// <param name="id">The taxon getting filtered by</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>Observation view models for each filtered post</returns>
    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {
        page = ValidPageNumber(page);

        var observationDTOs = await observationRepository.ReadPosts();

        List<ObservationDTO> filteredObservations = await taxonRepository.FilterByTaxon(page, id);

        return GetObservationViewModels(filteredObservations); 
    }
    
    /// <summary>
    /// Calls taxonRepository to add taxon to an existing observation
    /// </summary>
    /// <param name="id">The observation ID of the observation getting a taxon</param>
    /// <param name="taxon">The dwc_TaxonID or vernacular name of the taxon getting added</param>
    /// <returns></returns>
    public async Task AddTaxonToObservation(int id, string taxon) {
        Taxon tax;
        if(taxon.Contains(':')) {
            tax = taxonRepository.ReadTaxFromDWCName(taxon);
        } else {
            tax = taxonRepository.ReadTaxFromVernacularName(taxon);
        }
        var ob = observationRepository.ReadObservationWithID(id);
        await taxonRepository.AddTaxonToObservation(ob, tax);
    }

    /// <summary>
    /// Gets all taxons from taxonRepository
    /// </summary>
    /// <returns>A list of DTOs of all taxons</returns>
    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        List<TaxonDTO> taxonDTOs = await taxonRepository.GetAllTaxons();
        
        return taxonDTOs; 
    }
}
