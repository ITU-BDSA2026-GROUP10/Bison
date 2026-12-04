using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;

namespace Bison.Web.Pages;

public class MyFavoritesModel : PageModel
{
    private readonly IObservationService _observationService;
    private readonly IPostService _postService;
    // This is a comment
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public MyFavoritesModel(IObservationService observationService,IPostService postService)
    {
        _observationService = observationService;
        _postService = postService;
    }
    
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name); 
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetFavoritesFromAuthor(auth);

        /*Task <List<ObservationViewModel>> obsTask = await _service.GetFavoritesFromAuthor(auth);
        Observations =  obsTask;*/
        
        return Page();
    }

    public async Task<ActionResult> OnPostDisLike([FromQuery] int id)
    {
        var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name); //supposed to be name and then email, but both are email right now?
        await _observationService.RemoveFavorites(auth, id);
        //return RedirectToPage("Public");
        return RedirectToPage("MyFavorites");
    }
}
