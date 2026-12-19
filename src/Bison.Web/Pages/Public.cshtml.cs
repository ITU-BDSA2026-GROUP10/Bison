using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Bison.Core.Models;
using System.Transactions;
using Bison.Core.DTOs;

namespace Bison.Web.Pages;

public class PublicModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly ITaxonService _taxonService;
    public List<ObservationViewModel> Observations { get; set; }
    public List<TaxonDTO> Taxons { get; set; }
    public bool isDeletedUser{ get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public int counter {get; set;}
    public List<int> likedPosts {get; set;} = new();

    public PublicModel(IPostService postService, IObservationService observationService, ITaxonService taxonService)
    {
        _postService = postService;
        _observationService = observationService;
        _taxonService = taxonService;
    }

    /// <summary>
    /// Filters observations by taxon
    /// </summary>
    /// <param name="TaxonId">The id of the taxon</param>
    /// <returns>A redirect to the filtered Public page</returns>
    public async Task<ActionResult> OnPostFilter([FromForm] string TaxonId)
    {
        return RedirectToPage("Filter", new { taxonid = TaxonId });
    }

    /// <summary>
    /// Adds an observation to the author's favorites list 
    /// </summary>
    /// <param name="id">The id of the observation</param>
    /// <returns>A redirect to the Public page or forbid if the author is deleted</returns>
    public async Task<ActionResult> OnPostLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email); //supposed to be name and then email, but both are email right now
        if (auth.Name == "DeletedUser")
        {
            return Forbid();
        }
        counter++;
        await _observationService.AddFavorites(auth, id);
        likedPosts.Add(id);
        return RedirectToPage("Public");
    }

    /// <summary>
    /// Removes an observation from the author's favorites list
    /// </summary>
    /// <param name="id">The id of the observation</param>
    /// <returns>A redirect to the Public page or forbid if the author is deleted</returns>
    public async Task<ActionResult> OnPostDislike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        if (auth.Name == "DeletedUser")
        {
            return Forbid();
        }
        await _observationService.RemoveFavorites(auth, id);
        likedPosts.Remove(id);
        return RedirectToPage("Public");
    }

    /// <summary>
    /// Shows the observations from all authors on the Public page
    /// </summary>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>The Public Page</returns>
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetObservations(page);
        if(User.Identity.IsAuthenticated) {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
            var auth = await _postService.GetAuthor(name, email);
            if(auth.Name == "DeletedUser")
            {
                isDeletedUser = true;
            } else
            {
                isDeletedUser = false;
            }
            likedPosts = (List<int>) auth.FavoritePosts;
        }
       
        Taxons = await _taxonService.GetAllTaxons();
        return Page();
    }
    
}

