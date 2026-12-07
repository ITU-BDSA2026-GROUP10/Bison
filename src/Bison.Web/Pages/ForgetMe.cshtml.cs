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
using Microsoft.AspNetCore.Authorization;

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
   /// Sets the relevant posts field isDeleted to true.
   /// </summary>
   /// <param name="author">this person</param>
   /// <param name="page">the page number for pagination</param>
   /// <returns>new page</returns>
   [Authorize]
    public async Task<IActionResult> OnPostForgetAll([FromRoute] string author, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        if (User.Identity.IsAuthenticated)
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
            if (auth == null)
            {
                //maybe their username is not unique and we want them to change it...
                //how do we do that?
                return Forbid(); //Just until we figure it out
            }

            //var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name);
            await _observationService.DeleteObservationsByAuthor(auth.Email, page);
            await _commentService.DeleteCommentsByAuthor(auth.Email, page);
            await _proposalService.DeleteProposalsByAuthor(auth.Email, page);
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
    public async Task<IActionResult> OnPostForgetAuthor([FromRoute] string author/*, [FromRoute] string email*/)
    {
        if (User.Identity.IsAuthenticated)
        {
            string mail = User.Identity.Name;
            var parts = mail.Split('@');
            string name = parts[0];

            var auth = await _postService.GetAuthor(name, mail);
            //var auth = await _postService.GetAuthor(User.Identity.Name, User.Identity.Name);
            await _postService.DeleteAuthor(auth);
            await _postService.AnonymizeAuthor(auth);
            //update old observations and other posts to have a default user
            //Anonomys 
            //But don't delete anything actually (except maybe for author)*/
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
