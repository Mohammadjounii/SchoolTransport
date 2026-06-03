using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Zones;

public class CreateModel : PageModel
{
    private readonly IZoneService _zones;
    private readonly IRouteService _routes;

    public CreateModel(IZoneService zones, IRouteService routes)
    {
        _zones = zones;
        _routes = routes;
    }

    [BindProperty]
    public ZoneInput Input { get; set; } = new();

    public IEnumerable<RouteDto> AvailableRoutes { get; set; } = [];

    public async Task OnGetAsync() => await LoadRoutesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadRoutesAsync();
            return Page();
        }

        try
        {
            await _zones.CreateAsync(new ZoneRequest(Input.Name, Input.RouteIds));
            return RedirectToPage("Index");
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
            await LoadRoutesAsync();
            return Page();
        }
    }

    private async Task LoadRoutesAsync()
        => AvailableRoutes = (await _routes.GetAllAsync())
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name);

    public class ZoneInput
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<int> RouteIds { get; set; } = [];
    }
}
