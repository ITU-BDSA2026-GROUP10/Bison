using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;
using System.ComponentModel.Design;
using Bison.Infrastructure.Servies;
using System.Reflection.Metadata;

namespace Bison.Web.Pages;

public class AboutMeModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly ICommentService _commentService;
    private readonly IProposalService _proposalService;

     private readonly UserManager<ApplicationUser> _userManager;
    
     

    // This is a comment
    public List<ObservationViewModel> Observations { get; set; }
    public List<ObservationViewModel> Comments { get; set; }
    public List<ObservationViewModel> Proposals { get; set; }
    public int CurrentPage { get; set; }
    public string Text { get; set; }

    public string Author { get; set; }

    public AboutMeModel(UserManager<ApplicationUser> userManager, IPostService postService, IObservationService observationService, ICommentService commentService, IProposalService proposalService)
    {
        _postService = postService;
        _observationService = observationService;
        _commentService = commentService;
        _proposalService = proposalService;
        _userManager = userManager;
    }

    /// <summary>
    /// This returns to a different page where you can choose different options for forgetting
    /// </summary>
    /// <param name="author"></param>
    /// <returns>page</returns>
    public async Task<IActionResult> OnPostForget([FromRoute] string author)
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToPage("ForgetMe", new { author = author }); 
        }
        else
        {
            return Forbid();
        }
    }


    public async Task<ActionResult> OnGet([FromRoute] string author, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Task<List<ObservationViewModel>> obsTask = _observationService.GetObservationsFromAuthor(author, page);
        Task<List<ObservationViewModel>> commentTask = _commentService.GetCommentsFromAuthor(author, page);
        Task<List<ObservationViewModel>> proposalTask = _proposalService.GetProposalsFromAuthor(author, page);
        Observations = await obsTask;
        Comments = await commentTask;
        Proposals = await proposalTask;
        return Page();
    }
}