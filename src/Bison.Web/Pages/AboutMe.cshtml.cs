using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Bison.Core.Models;

namespace Bison.Web.Pages;

public class AboutMeModel : PageModel
{
    private readonly IObservationService _service;
    // This is a comment
    public List<ObservationViewModel> Observations { get; set; }

    public int CurrentPage { get; set; }
    public string Text { get; set; }

    public string Author { get; set; }

    public AboutMeModel(IObservationService service)
    {
        _service = service;
    }

    public async Task<ActionResult> OnGet([FromRoute] string author, [FromQuery] int page)
    {
        CurrentPage = ObservationService.ValidPageNumber(page);
        Task<List<ObservationViewModel>> obsTask = _service.GetObservationsFromAuthor(author, page);
        Observations = await obsTask;
        return Page();
    }

}
