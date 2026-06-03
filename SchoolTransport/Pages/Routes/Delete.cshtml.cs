using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Routes;

public class DeleteModel : PageModel
{
    private readonly IRouteService _routes;
    public DeleteModel(IRouteService routes) => _routes = routes;

    public RouteDto Route { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);
        if (route is null) return NotFound();

        Route = route;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var deleted = await _routes.DeleteAsync(id);
        if (!deleted) return NotFound();

        return RedirectToPage("Index");
    }
}
