using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;
using System.Runtime.InteropServices;

namespace Bison.Web.Pages;

public class MyFavoritesModel : PageModel
{
    private readonly IObservationService _observationService;
    private readonly IPostService _postService;
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}
    public List<int> likedPosts {get; set;} = new();
    public MyFavoritesModel(IObservationService observationService,IPostService postService)
    {
        _observationService = observationService;
        _postService = postService;
    }
    
    public async Task<ActionResult> OnGet([FromQuery] int page, [FromRoute] string author)
    {
        if (author != User.Identity.Name)
        {
            return NotFound();
        }
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];


        var auth = await _postService.GetAuthor(email, email); 
        if(auth.Name == "DeletedUser")
        {
            return NotFound();
        }
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetFavoritesFromAuthor(auth, CurrentPage);
        likedPosts = (List<int>) auth.FavoritePosts;
        /*Task <List<ObservationViewModel>> obsTask = await _service.GetFavoritesFromAuthor(auth);
        Observations =  obsTask;*/
        
        return Page();
    }

    public async Task<ActionResult> OnPostDisLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(email, email); //supposed to be name and then email, but both are email right now due to uniqueness
        await _observationService.RemoveFavorites(auth, id);
        //return RedirectToPage("Public");
        return RedirectToPage("MyFavorites");
    }
}
