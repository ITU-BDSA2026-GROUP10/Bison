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

    public FilterModel(ITaxonService service, IPostService postService, IObservationService observationService)
    {
        _service = service;
        _postService = postService;
        _observationService = observationService;
    }
    public async Task<ActionResult> OnPostLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        await _observationService.AddFavorites(auth, id);
        likedPosts.Add(id);
        return RedirectToPage("Filter");
    }

     public async Task<ActionResult> OnPostDislike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        await _observationService.RemoveFavorites(auth, id);
        likedPosts.Remove(id);
        return RedirectToPage("Filter");
    }

    public async Task<ActionResult> OnGet([FromQuery] string id, [FromQuery] int page)
    {
        //Observations = await _service.GetObservationsDTO(page);

        Observations = await _service.GetObservationsFromTaxonID(id, page);
        /*Observations = await _service.GetObservationsFromTaxonId();
        Observations = await _service.GetObservationFromID(id, page);*/
        if(User.Identity.IsAuthenticated) {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
            var auth = await _postService.GetAuthor(name, email);
            likedPosts = (List<int>) auth.FavoritePosts;
        }
        
        return Page();
    }
}
