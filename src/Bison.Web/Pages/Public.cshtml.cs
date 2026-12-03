using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Bison.Core.Models;
using System.Transactions;

namespace Bison.Web.Pages;

public class PublicModel : PageModel
{
    private readonly IPostService postService;
    private readonly IObservationService observationService;
    public List<ObservationViewModel> Observations { get; set; }
    
    //public List<CommentViewModel> Comments { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public int counter {get; set;}

    public PublicModel(IPostService postService, IObservationService observationService)
    {
        this.postService = postService;
        this.observationService = observationService;
    }

    public async Task<ActionResult> OnPostLike([FromQuery] int id)
    {
        var auth = await postService.GetAuthor(User.Identity.Name, User.Identity.Name); //supposed to be name and then email, but both are email right now?
        counter++;
        await postService.AddFavorites(auth, id);
        return RedirectToPage("Public");
        //return Page();
    }
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        CurrentPage = postService.ValidPageNumber(page);
        Observations = await observationService.GetObservations(page);
        return Page();
    }
    
}

