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
    public int AddObservationPost(Author author, string text);
    public int AddObservationPostWithPicture(Author author, string text, string license);
    public Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page);
    public Task AddFavorites(Author author, int id);
    public Task RemoveFavorites(Author author, int id);
    public Task AddTaxonToObservation(int id, string taxon);
}

public class ObservationService : PostService, IObservationService
{
    
    private IObservationRepository observationRepository;
    private IPostRepository postRepository;
    private ITaxonRepository taxonRepository;

    public ObservationService(IObservationRepository observationRepository, IPostRepository postRepository, ITaxonRepository taxonRepository) : base(postRepository)
    {
        this.observationRepository = observationRepository;
        this.postRepository = postRepository;
        this.taxonRepository = taxonRepository;
    }

    public async Task<List<ObservationViewModel>> GetObservations(int page)
    {
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadPosts(page);
        return GetObservationViewModels(observationDTOs);
    } 

    public async Task<List<ObservationViewModel>> GetObservationsFromAuthor(string author, int page) 
    {
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadPostsByAuthor(author, page);

        return GetObservationViewModels(observationDTOs);
    }

    public async Task<List<ObservationViewModel>> GetObservationFromID(int id, int page)
    {

        if (id == 0) 
        {
            return await GetObservations(1);
        } else if (page == 0)
        {
            page = 1;
        }
        var observationDTOs = await observationRepository.ReadPostWithID(id);     
        return GetObservationViewModels(observationDTOs); 
    }

    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {

        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadObservationsWithTaxonId(id, page);
        return GetObservationViewModels(observationDTOs);
    }

    public static string UnixTimeStampToDateTimeString(double unixTimeStamp)
    {
        DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
        dateTime = dateTime.AddSeconds(unixTimeStamp);
        return dateTime.ToString("G", System.Globalization.DateTimeFormatInfo.InvariantInfo);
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
        observationRepository.AddPost(obs);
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
        observationRepository.AddPost(obs);
        return postid;
    }

    public async Task AddFavorites(Author author, int id)
    {
        await observationRepository.AddFavorites(author, id);
    }

    public async Task RemoveFavorites(Author author, int id)
    {
        await observationRepository.RemoveFavorites(author, id);
    }
    public async Task<List<ObservationViewModel>> GetFavoritesFromAuthor(Author author, int page)
    {
        List<ObservationViewModel> observations = new List<ObservationViewModel>();

        //var observationDTOs = author.FavoritePosts;//await postRepository.GetFavoritesFromAuthor(author);

        //var observationDTOs = await observationRepository.GetFavoritesFromAuthor(author);
        page = ValidPageNumber(page);
        var observationDTOs = await observationRepository.ReadFavoriteObservationsFromAuthor(author, page);
        /*foreach(var DTO in observationDTOs)
        {
            //var post = await postRepository.ReadPostWithID();
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License));
        }
        return observations;*/
        return GetObservationViewModels(observationDTOs);
    }
    public async Task AddTaxonToObservation(int id, string taxon) {
        Taxon tax;
        if(taxon.Contains(':')) {
            tax = taxonRepository.ReadTaxFromDWCName(taxon);
        } else {
            tax = taxonRepository.ReadTaxFromVernacularName(taxon);
        }
        Console.WriteLine("################################################TAXON ID: " + tax.dwc_TaxonID);
        await observationRepository.AddTaxonToObservation(id, tax);
    }
}
