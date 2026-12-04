using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;

namespace Bison.Web.Pages;

public class MyFavoritesModel : PageModel
{
    private readonly IObservationService _service;
    // This is a comment
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public MyFavoritesModel(IObservationService service)
    {
        _service = service;
    }
    
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        
        var auth = await _service.GetAuthor(name, email); 
        CurrentPage = ObservationService.ValidPageNumber(page);
        Observations = await _service.GetFavoritesFromAuthor(auth);

        /*Task <List<ObservationViewModel>> obsTask = await _service.GetFavoritesFromAuthor(auth);
        Observations =  obsTask;*/
        
        return Page();
    }

    public async Task<ActionResult> OnPostDisLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _service.GetAuthor(name, email); //supposed to be name and then email, but both are email right now?
        await _service.RemoveFavorites(auth, id);
        //return RedirectToPage("Public");
        return RedirectToPage("MyFavorites");
    }
}
