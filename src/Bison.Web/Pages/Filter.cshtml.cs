using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;

namespace Bison.Web.Pages;

public class FilterModel : PageModel
{
    private readonly ITaxonService _service;
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    public List<ObservationViewModel> Observations { get; set; }
    public List<int> likedPosts {get; set;} = new();
    public int CurrentPage { get; set; }
    public bool isDeletedUser { get; set; }

    public FilterModel(ITaxonService service, IPostService postService, IObservationService observationService)
    {
        _service = service;
        _postService = postService;
        _observationService = observationService;
    }
    
    /// <summary>
    /// Adds a new post to an author's favorite's list
    /// </summary>
    /// <param name="taxonid">The taxon getting filtered by</param>
    /// <param name="id">The id of the liked observation</param>
    /// <returns>
    /// Redirects to the page of observations filtered by the taxonId if the author is not deleted,
    /// otherwise it returns a forbid page
    /// </returns>
    public async Task<ActionResult> OnPostLike([FromRoute] string taxonid, [FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        if (auth.Name == "DeletedUser")
        {
            return Forbid();
        }
        await _observationService.AddFavorites(auth, id);
        likedPosts.Add(id);
        return RedirectToPage("Filter", new {taxonid = taxonid});
    }

    /// <summary>
    /// Removes a liked post from an author's favorite's list
    /// </summary>
    /// <param name="taxonid">The taxon getting filtered by</param>
    /// <param name="id">The id of the unliked observation</param>
    /// <returns>
    /// Redirects to the page of observations filtered by the taxonId if the author is not deleted, 
    /// otherwise it returns a forbid page
    /// </returns>
     public async Task<ActionResult> OnPostDislike([FromRoute] string taxonid, [FromQuery] int id)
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
        return RedirectToPage("Filter");
    }

    /// <summary>
    /// Displays the observations of a specific taxon or a subtaxon
    /// </summary>
    /// <param name="taxonid">The id of the taxon used for filtering</param>
    /// <param name="page">The page number used for pagination</param>
    /// <returns>The page with filtered observations</returns>
    public async Task<ActionResult> OnGet([FromRoute] string taxonid, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _service.GetObservationsFromTaxonID(taxonid, page);
        
        if(User.Identity.IsAuthenticated) {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
            var auth = await _postService.GetAuthor(name, email);
            if (auth.Name == "DeletedUser")
            {
                isDeletedUser = true;
            }
            else
            {
                isDeletedUser = false;
            }
            likedPosts = (List<int>) auth.FavoritePosts;
        }
        
        return Page();
    }
}