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
    private readonly UserManager<ApplicationUser> _userManager;
     
     
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public MyFavoritesModel(UserManager<ApplicationUser> userManager, IObservationService observationService,IPostService postService)
    {
        _observationService = observationService;
        _postService = postService;
        _userManager = userManager;
    }
    
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        
        var auth = await _postService.GetAuthor(name, email);
        var me = await _userManager.GetUserAsync(User);
        var mail = await _userManager.GetEmailAsync(me); //This is out unique identifyier
        if (mail != auth.Email)
        {
            return Forbid();
        } 

        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetFavoritesFromAuthor(auth);

        /*Task <List<ObservationViewModel>> obsTask = await _service.GetFavoritesFromAuthor(auth);
        Observations =  obsTask;*/
        
        return Page();
    }

    public async Task<ActionResult> OnPostDisLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email); //supposed to be name and then email, but both are email right now?
        var me = await _userManager.GetUserAsync(User);
        var mail = await _userManager.GetEmailAsync(me); //This is out unique identifyier
        if (mail != auth.Email)
        {
            return Forbid();
        } 

        await _observationService.RemoveFavorites(auth, id);
        //return RedirectToPage("Public");
        return RedirectToPage("MyFavorites");
    }
}
