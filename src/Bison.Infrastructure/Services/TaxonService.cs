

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
    public void filteredObservations(List<Observation> observations);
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

    /*public List<ObservationDTO> Filter(string id, List<ObservationDTO> observations){
        List <ObservationDTO> filteredObservations = new List<ObservationDTO>();
        
        foreach(var ob in observations){
            if(ob.Taxon != null)
            {
                if(ob.Taxon.Parent != null)
                {
                    Console.WriteLine("I HAVE A PARENT!!!!!!!!!!");
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!My Vernacular name:" + ob.Taxon.VernacularName);
                    /*Console.WriteLine("!!!!!!!!!!!!!!!!!!Parent Vernacular name:" + ob.Taxon.Parent.VernacularName);
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!My dwc_TaxonID name:" + ob.Taxon.dwc_TaxonID);
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!Parent dwc_TaxonID name:" + ob.Taxon.Parent.dwc_TaxonID);*/
                /*}


                if(ob.Taxon.VernacularName != null)
                {
                    
                    if(ob.Taxon.VernacularName.Equals(id)) {
                        filteredObservations.Add(ob);
                    } else if (ob.Taxon.Parent != null /*&& (ob.Taxon.Parent.VernacularName == id || ob.Taxon.Parent.dwc_TaxonID == id)){*/
                        /*var parent = ob.Taxon.Parent;
                        while (parent != null)
                        { 
                            //Console.WriteLine("I HAVE A PARENT!!!!!!!!!!");
                            //Console.WriteLine("!!!!!!!!!!!!!!!!!!My Vernacular name:" + ob.Taxon.VernacularName);
                            if (/*ob.Taxon.Parent != null && *//*ob.Taxon.Parent.VernacularName == id || ob.Taxon.Parent.dwc_TaxonID == id){
                                filteredObservations.Add(ob);
                            }
                            parent = parent.Parent;
                            Console.WriteLine("new parent");
                        }
                        /*filteredObservations.Add(ob);
                        Console.WriteLine("!!!!!!!!!!!!!!!!!!Parent name:" + ob.Taxon.Parent.VernacularName);
                        Console.WriteLine("!!!!!!!!!!!!!!!!!!My name:" + ob.Taxon.VernacularName);
                        
                        if(ob.Taxon.Children != null)
                        {
                            foreach (var child in ob.Taxon.Children){
                                if(child.VernacularName.Equals(id)){
                                    filteredObservations.Add(ob);
                                }
                            }
                        }
                        */
                    /*} 
                } else
                {
                    if(ob.Taxon.dwc_TaxonID.Equals(id)) {
                        filteredObservations.Add(ob);
                    } else {
                        if (ob.Taxon.Parent != null /*&& (ob.Taxon.Parent.VernacularName == id || ob.Taxon.Parent.dwc_TaxonID == id)){*/
                        //{
                            /*Console.WriteLine("!!!!!!!!!!!!!!!!!!Parent name:" + ob.Taxon.Parent.dwc_TaxonID);
                            Console.WriteLine("!!!!!!!!!!!!!!!!!!My name:" + ob.Taxon.dwc_TaxonID);
                        
                            filteredObservations.Add(ob);*/
                            /*var parent = ob.Taxon.Parent;
                            while (parent != null)
                            { 
                                if (/*ob.Taxon.Parent != null &&*/ /*ob.Taxon.Parent.VernacularName == id || ob.Taxon.Parent.dwc_TaxonID == id){
                                    filteredObservations.Add(ob);
                                }
                                parent = parent.Parent;
                                Console.WriteLine("new parent");
                            }
                        }
                        /*if(ob.Taxon.Children != null)
                        {
                            foreach (var child in ob.Taxon.Children){
                                if(child.dwc_TaxonID.Equals(id)){
                                    filteredObservations.Add(ob);
                                }
                            }
                        }*/
                    /*
                    }
                }
                } 
            }
        }
        return filteredObservations;
    }*/


    public async Task<List<ObservationViewModel>> GetObservationsFromTaxonID(string id, int page)
    {
        page = ValidPageNumber(page);

        var observationDTOs = await observationRepository.ReadPosts();

        List<ObservationDTO> filteredObservations = await taxonRepository.FilterByTaxon(page, id);

        //List<ObservationDTO> filteredObservations = Filter(id, observationDTOs);
        /*List<ObservationViewModel> observations = new List<ObservationViewModel>();
       // List<ObservationDTO> filteredObservations = Filter(id, observationDTOs);
        List<ObservationDTO> filteredObservations = await postRepository.FilterByTaxon(page, id);
        List<ObservationViewModel> observations = new List<ObservationViewModel>();
        //var observationDTOs = await postRepository.ReadObservationsWithTaxonId(id, page);
        foreach (var DTO in filteredObservations)
        {
            observations.Add(new ObservationViewModel(DTO.AuthorName, DTO.Text, DTO.TimeStamp.ToString(), DTO.PostID, typeof(Observation), DTO.License, null));
        }*/
        
        return GetObservationViewModels(filteredObservations); 
    }

    public static int ValidPageNumber(int page) {
        if (page <= 0)
        {
            page = 1;
        }

        return page;
    }
    public void filteredObservations(List<Observation> observations)
    {
        //Filter.__default.FilterWrapped(observations);

    }

    public async Task<List<TaxonDTO>> GetAllTaxons ()
    {
        List<TaxonDTO> taxonDTOs = await taxonRepository.GetAllTaxons();
        
        return taxonDTOs; 
    }
}
