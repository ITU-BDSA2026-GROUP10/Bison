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
    private readonly IObservationService observationService;
    private readonly IPostService postService;
    // This is a comment
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public MyFavoritesModel(IObservationService observationService,IPostService postService)
    {
        this.observationService = observationService;
        this.postService = postService;
    }
    
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        var auth = await postService.GetAuthor(User.Identity.Name, User.Identity.Name); 
        CurrentPage = postService.ValidPageNumber(page);
        Observations = await postService.GetFavoritesFromAuthor(auth);

        /*Task <List<ObservationViewModel>> obsTask = await _service.GetFavoritesFromAuthor(auth);
        Observations =  obsTask;*/
        
        return Page();
    }
}
