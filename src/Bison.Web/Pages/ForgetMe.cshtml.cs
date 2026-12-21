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

public class ForgetMeModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly ICommentService _commentService;
    private readonly IProposalService _proposalService;

    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public List<ObservationViewModel> Observations { get; set; }
    public List<ObservationViewModel> Comments { get; set; }
    public List<ObservationViewModel> Proposals { get; set; }
    public int CurrentPage { get; set; }
    public string Text { get; set; }

    public string Author { get; set; }

    public ForgetMeModel(
        IPostService postService, 
        IObservationService observationService, 
        ICommentService commentService, 
        IProposalService proposalService,
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager
        )
    {
        _postService = postService;
        _observationService = observationService;
        _commentService = commentService;
        _proposalService = proposalService;
        _userManager = userManager;
        _signInManager = signInManager;
    }

   /// <summary>
   /// Gets all the authors posts which is observations, comments and proposals and call the service methods for setting their values
   /// After posts are "deleted" the authors values are also set to deleted
   /// </summary>
   /// <param name="author">This persons email (unique)</param>
   /// <param name="page">The page number for pagination</param>
   /// <returns>New public page if they are authorized and authenticated otherwise a forbid page</returns>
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

            //From here i tried to follow this: https://www.iditect.com/faq/csharp/how-to-sign-out-other-user-in-aspnet-core-identity.html
            /*var useridtosignout = auth.AuthorId;
            //var user = await _userManager.FindByClaimAsync(User);
            var user = await _userManager.FindByIdAsync(useridtosignout);
            if (user == null)
            {
                return RedirectToPage("Public");
            }
            
            var schemes = await _signInManager.GetExternalAuthenticationSchemesAsync();
            foreach (var scheme in schemes)
            {
                await _signInManager.SignOutAsync(scheme.Name);
            }*/

            return RedirectToPage("Public");
        }
        else
        {
            return Forbid();
        }
    }
    
    /// <summary>
    /// Gets the author and updates their name to "DeletedUser" by calling service anonymize author.
    /// The authors posts will stay but their real username won't show up
    /// </summary>
    /// <param name="author">The authors unique email</param>
    /// <returns>The Public Page if the author is authenticated and authorized otherwise a forbid page</returns>
    public async Task<IActionResult> OnPostForgetAuthor([FromRoute] string author)
    {
        if (User.Identity.IsAuthenticated && User.Identity.Name == author)
        {
            var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name);
            //update old observations and other posts to have a default user
            //Anonomys 
            //But don't delete anything actually (except maybe for author)
            await _postService.AnonymizeAuthor(auth);
            return RedirectToPage("Public");
        }
        else
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Authorizes the user and returns all their posts
    /// </summary>
    /// <param name="author">The authors unique email</param>
    /// <param name="page">The page number for pagination</param>
    /// <returns>The forgetMe page if access is allowed otherwise not found</returns>
    public async Task<ActionResult> OnGet([FromRoute] string author, [FromQuery] int page)
    {
        if (author != User.Identity.Name)
        {
            return NotFound();
        }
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
