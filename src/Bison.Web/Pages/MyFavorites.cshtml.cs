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
    
    /// <summary>
    /// OnGet displays a user's "My Favorites" Page
    /// </summary>
    /// <param name="page">The page number for pagination</param>
    /// <param name="author">The authors unique email</param>
    /// <returns>The My Favorites page if access is allowed otherwise not found</returns>
    public async Task<ActionResult> OnGet([FromQuery] int page, [FromRoute] string author)
    {
        if (author != User.Identity.Name)
        {
            return NotFound();
        }
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];

        var auth = await _postService.GetAuthor(name, email); 
        if(auth.Name == "DeletedUser")
        {
            return NotFound();
        }
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetFavoritesFromAuthor(auth, CurrentPage);
        likedPosts = (List<int>) auth.FavoritePosts;
        
        return Page();
    }

    /// <summary>
    /// OnPostDisLike calls the service to remove a post from the user's favorites
    /// </summary>
    /// <param name="id">The id of the post to remove from favorites</param>
    /// <returns>The My Favorites page</returns>
    public async Task<ActionResult> OnPostDisLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        await _observationService.RemoveFavorites(auth, id);
        return RedirectToPage("MyFavorites");
    }
}