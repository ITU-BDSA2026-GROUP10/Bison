using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;
using Bison.Core.DTOs;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;

namespace Bison.Web.Pages;

public class UserTimelineModel : PageModel
{
    private readonly IPostService _postService;
    private readonly IObservationService _observationService;
    private readonly ITaxonService _taxonService;
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text {get; set;}

    public string Author {get; set;}
    public IFormFile? Photo {get; set;}
    public string? License {get; set;}
    public List<int> likedPosts {get; set;} = new();
    public List<TaxonDTO> Taxons {get; set;}

    public UserTimelineModel(IPostService postService, IObservationService observationService, ITaxonService taxonService)
    {
        _postService = postService;
        _observationService = observationService;
        _taxonService = taxonService;
    }
    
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
        return RedirectToPage("UserTimeline", new { authorId = auth.AuthorId });
    }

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
        return RedirectToPage("UserTimeline", new { authorId = auth.AuthorId });
    }

    public async Task<IActionResult> OnPost([FromForm] string observation, [FromForm] IFormFile photo, [FromForm] string license, [FromForm] string TaxonId, [FromRoute] string author, [FromQuery] int page)
    {
        Text = observation;
        Photo = photo;
        License = license;
        Console.WriteLine("Chosen taxon: " + TaxonId);
        
        string email = User.Identity.Name;
        var parts = email.Split('@');
        string name = parts[0];
        if(observation != null) {

            if (User.Identity.IsAuthenticated && email == author)
            {   
                var auth = await _postService.GetAuthor(name, email); //supposed to be name and then email
                //_service.AddObservationPost(auth, observation);
                
                if (auth.Name == "DeletedUser")
                {
                    return Forbid();
                }

                int id = 0;
                if(Photo == null)
                {
                    id = _observationService.AddObservationPost(auth, Text);
                } 

                if(Photo != null && Photo.Length > 0)
                {
                    id = _observationService.AddObservationPostWithPicture(auth, Text, License);
                    var path = Path.Combine("wwwroot/uploads", id.ToString());
                    path = path + ".png";
                    await using var stream = new FileStream(path, FileMode.Create);
                    await Photo.CopyToAsync(stream);
                } 

                if(TaxonId != "---") {
                    _taxonService.AddTaxonToObservation(id, TaxonId);
                }
                Console.WriteLine(author + " har lavet denne observation " + Text);
                return RedirectToPage("/UserTimeline", new { authorId = auth.AuthorId });
                //evt send back which page to redirect to
            } else
            {
                return Forbid();
            }
        } else {
            
            //Taxons = await _taxonService.GetAllTaxons();
            return await OnGet(author, page);
        }
        
    }

    public async Task<ActionResult> OnGet([FromRoute] string author, [FromQuery] int page)
    {
        if(User.Identity.IsAuthenticated) {
            string mail = User.Identity.Name;
            var authorParts = mail.Split('@');
            string authorName = authorParts[0];
            var pageAuthor = await _postService.GetAuthor(authorName, mail);

            //this user is not allowed to be deleted and another than themselves
            if (pageAuthor.Email != User.Identity.Name)
            {
                //Do not return here becuase this page also gets used for seeing any authors posts
                return NotFound();
            }
            if (pageAuthor.Name == "DeletedUser")
            {
                return NotFound();
            }
        }
        
        string email1 = author;
        var pageAuthor1 = await _postService.GetAuthor(author, email1);        

        CurrentPage = _postService.ValidPageNumber(page);
        Task <List<ObservationViewModel>> obsTask = _observationService.GetObservationsFromAuthor(author,page);
        Observations = await obsTask;
        if(User.Identity.IsAuthenticated && User.Identity.Name is not null) {
            string email = User.Identity.Name;
            var parts = email.Split('@');
            string name = parts[0];
            var auth = await _postService.GetAuthor(name, email);
            likedPosts = (List<int>) auth.FavoritePosts;
        }
        Taxons = await _taxonService.GetAllTaxons();
        return Page();
    }
}