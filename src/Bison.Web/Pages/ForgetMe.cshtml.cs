using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;
using System.ComponentModel.Design;
using Bison.Infrastructure.Servies;

namespace Bison.Web.Pages;

public class ForgetMeModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly ICommentService _commentService;
    private readonly IProposalService _proposalService;

    public List<ObservationViewModel> Observations { get; set; }
    public List<ObservationViewModel> Comments { get; set; }
    public List<ObservationViewModel> Proposals { get; set; }
    public int CurrentPage { get; set; }
    public string Text { get; set; }

    public string Author { get; set; }

    public ForgetMeModel(IPostService postService, IObservationService observationService, ICommentService commentService, IProposalService proposalService)
    {
        _postService = postService;
        _observationService = observationService;
        _commentService = commentService;
        _proposalService = proposalService;
    }

   /// <summary>
   /// Sets the relevant posts field isDeleted to true.
   /// </summary>
   /// <param name="author">this person</param>
   /// <param name="page">the page number for pagination</param>
   /// <returns>new page</returns>
    public async Task<IActionResult> OnPostForgetAll([FromRoute] string author, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        if (User.Identity.IsAuthenticated && User.Identity.Name == author)
        {
            var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name);
            await _observationService.DeleteObservationsByAuthor(auth.Name, page);
            await _commentService.DeleteCommentsByAuthor(auth.Name, page);
            await _proposalService.DeleteProposalsByAuthor(auth.Name, page);
            await _postService.DeleteAuthor(auth);
            //SignInManager.SignOutAsync(User);
            return RedirectToPage("Public");
        }
        else
        {
            return Forbid();
        }

    }
    public async Task<IActionResult> OnPostForgetAuthor([FromRoute] string author)
    {
        if (User.Identity.IsAuthenticated && User.Identity.Name == author)
        {
            //update old observations and other posts to have a default user
            //Anonomys 
            //But don't delete anything actually (except maybe for author)
            return RedirectToPage("Public");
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
