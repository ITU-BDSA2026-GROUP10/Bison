using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Bison.Infrastructure.Services;
using Bison.Infrastructure.ViewModel;

namespace Bison.Web.Pages;

public class FilterModel : PageModel
{
    private readonly ITaxonService _service;
    public List<ObservationViewModel> Observations { get; set; }

    public FilterModel(ITaxonService service)
    {
        _service = service;
    }

    public async Task<ActionResult> OnGet([FromQuery] string id, [FromQuery] int page)
    {
        Observations = await _service.GetObservationsFromTaxonID(id, page);
        return Page();
    }
}
