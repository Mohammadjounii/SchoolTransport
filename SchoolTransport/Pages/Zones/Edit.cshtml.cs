using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Zones;

public class EditModel : PageModel
{
    private readonly IZoneService _zones;
    private readonly IRouteService _routes;

    public EditModel(IZoneService zones, IRouteService routes)
    {
        _zones = zones;
        _routes = routes;
    }

    [BindProperty]
    public ZoneInput Input { get; set; } = new();

    public IEnumerable<RouteDto> AvailableRoutes { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var zone = await _zones.GetByIdAsync(id);
        if (zone is null) return NotFound();

        Input = new ZoneInput
        {
            Id = id,
            Name = zone.Name,
            RouteIds = zone.Routes.Select(r => r.Id).ToList()
        };

        await LoadRoutesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadRoutesAsync();
            return Page();
        }

        try
        {
            var updated = await _zones.UpdateAsync(Input.Id, new ZoneRequest(Input.Name, Input.RouteIds));
            if (!updated) return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
            await LoadRoutesAsync();
            return Page();
        }

        return RedirectToPage("Index");
    }

    private async Task LoadRoutesAsync()
        => AvailableRoutes = (await _routes.GetAllAsync())
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name);

    public class ZoneInput
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<int> RouteIds { get; set; } = [];
    }
}
