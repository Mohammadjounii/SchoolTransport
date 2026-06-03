using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Zones;

public class IndexModel : PageModel
{
    private readonly IZoneService _zones;
    public IndexModel(IZoneService zones) => _zones = zones;

    public IEnumerable<ZoneDto> Zones { get; set; } = [];

    public async Task OnGetAsync() => Zones = await _zones.GetAllAsync();

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _zones.DeleteAsync(id);
        return RedirectToPage();
    }
}
