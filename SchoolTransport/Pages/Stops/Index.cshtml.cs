using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Stops;

public class IndexModel : PageModel
{
    private readonly IStopService _stops;
    public IndexModel(IStopService stops) => _stops = stops;

    public IEnumerable<StopDto> Stops { get; set; } = [];
    public string? Search { get; set; }

    public async Task OnGetAsync(string? search)
    {
        Search = search;
        Stops = await _stops.GetAllAsync(search);
    }
}
