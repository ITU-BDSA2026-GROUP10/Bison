using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;

namespace Bison.Web.Pages;

public class FilterModel : PageModel
{
    private readonly ITaxonService _service;
    private readonly IPostService _postService;
    public List<ObservationViewModel> Observations { get; set; }
    public int CurrentPage { get; set; }

    public FilterModel(ITaxonService service, IPostService postService)
    {
        _service = service;
        _postService = postService;
    }

    public async Task<ActionResult> OnGet([FromRoute] string id, [FromQuery] int page)
    {
        CurrentPage = _postService.ValidPageNumber(page);
        Observations = await _service.GetObservationsFromTaxonID(id, page);
        return Page();
    }
}
