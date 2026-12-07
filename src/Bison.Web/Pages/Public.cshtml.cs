using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Bison.Core.Models;
using System.Transactions;

namespace Bison.Web.Pages;

public class PublicModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly UserManager<ApplicationUser> _userManager;
    
    public List<ObservationViewModel> Observations { get; set; }
    
    //public List<CommentViewModel> Comments { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}

    public int counter {get; set;}

    public PublicModel(UserManager<ApplicationUser> userManager, IPostService postService, IObservationService observationService)
    {
        _postService = postService;
        _observationService = observationService;
        _userManager = userManager;
    }

    public async Task<ActionResult> OnPostLike([FromQuery] int id)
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

        counter++;
        await _observationService.AddFavorites(auth, id);
        return RedirectToPage("Public");
        //return Page();
    }
    public async Task<ActionResult> OnGet([FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetObservations(page);
        return Page();
    }
    
}

