using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using Bison.Core.Models;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Bison.Core.DTOs;
using Bison.Infrastructure.Servies;

namespace Bison.Web.Pages;

public class ObIdModel : PageModel
{
    private readonly IPostService _postService;
    private readonly ITaxonService _taxonService;
    private readonly ICommentService _commentService;
    private readonly IProposalService _proposalService;
    private readonly IObservationService _observationService;
    public List<ObservationViewModel> Observations { get; set; }
    public List<ObservationViewModel> Comments { get; set; }
    public List<ObservationViewModel> Proposals { get; set; }
    public List<TaxonDTO> Taxons {get; set;}
    public List<int> likedPosts { get; set; } = new();
    public bool isDeletedUser { get; set; }

    public int CurrentPage { get; set; }

    public ObIdModel(IPostService postService, ITaxonService taxonService, ICommentService commentService, IProposalService proposalService, IObservationService observationService)
    {
        _postService = postService;
        _taxonService = taxonService;
        _commentService = commentService;
        _proposalService = proposalService;
        _observationService = observationService;
    }
    
    /// <summary>
    /// Posts a comment to an observation
    /// </summary>
    /// <param name="comment">The text for the comment</param>
    /// <param name="id">The id of the observation the comment is for</param>
    /// <returns>If user is authenticated it returns the ObId page with the new comment, else it returns forbid</returns>
    public async Task<IActionResult> OnPostComment([FromForm] string comment, [FromQuery] int id)
    {  
        if (User.Identity.IsAuthenticated)
        {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
        
            var auth = await _postService.GetAuthor(name, email);
            if (auth.Name == "DeletedUser")
            {
                return RedirectToPage("/ObId", new { id = id });
            }
            await _commentService.AddCommentPost(auth, comment, id);
            return RedirectToPage("/ObId", new { id = id });
        }
        else
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Posts a proposal to an observation
    /// </summary>
    /// <param name="proposal">The text for the proposal</param>
    /// <param name="id">The id of the observation the comment is for</param>
    /// <param name="taxonId">The id of the taxon being proposed</param>
    /// <returns>If user is authenticated it returns the ObId page with the new proposal, else it returns forbid</returns>
    public async Task<ActionResult> OnPostProposal([FromForm] string? proposal, [FromQuery] int id, [FromForm] string taxonId)
    {
        if (User.Identity.IsAuthenticated)
        {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
        
            var auth = await _postService.GetAuthor(name, email); //supposed to be name and then email, but both are email right now
            if (auth.Name == "DeletedUser")
            {
                return RedirectToPage("/ObId", new { id = id });
            }
            await _proposalService.AddProposalPost(auth, proposal, id, taxonId);
            return RedirectToPage("/ObId", new { id = id });
        }
        else
        {
            return Forbid();
        }
    }

    /// <summary>
    /// Adds a new post to an author's favorites list
    /// </summary>
    /// <param name="id">The id of the liked observation</param>
    /// <returns>Redirects to the observation detail page if user is not deleted, otherwise it returns forbid</returns>
    public async Task<ActionResult> OnPostLike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        if (auth.Name == "DeletedUser")
        {
            return Forbid();
        }
        await _observationService.AddFavorites(auth, id);
        likedPosts.Add(id);
        return RedirectToPage("ObId", new { id = id });
    }
    
    /// <summary>
    /// Removes a liked post from an author's favorites list
    /// </summary>
    /// <param name="id">The id of the unliked observation</param>
    /// <returns>Redirects to the observation detail page if user is not deleted, otherwise it returns forbid</returns>
     public async Task<ActionResult> OnPostDislike([FromQuery] int id)
    {
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        var auth = await _postService.GetAuthor(name, email);
        if (auth.Name == "DeletedUser")
        {
            return Forbid();
        }
        await _observationService.RemoveFavorites(auth, id);
        likedPosts.Remove(id);
        return RedirectToPage("ObId", new { id = id });
    }

    /// <summary>
    /// Gets the observation details page of a given observation, containing all comments and proposals for the observation
    /// </summary>
    /// <param name="id">The id of the observation</param>
    /// <param name="page">Used for pagination</param>
    /// <returns>Returns the observation details page</returns>
    public async Task<ActionResult> OnGetAsync ([FromQuery] int id, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _observationService.GetObservationFromID(id, page);
        Taxons = await _taxonService.GetAllTaxons();
        Comments = await _commentService.GetCommentsFromObID(id, page);
        Proposals = await _proposalService.GetProposalsFromObID(id, page);

        if(User.Identity.IsAuthenticated) {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
            var auth = await _postService.GetAuthor(name, email);
            if(auth.Name == "DeletedUser")
            {
                isDeletedUser = true;
            } else
            {
                isDeletedUser = false;
            }
            likedPosts = (List<int>) auth.FavoritePosts;
        }
        return Page();
    }
}