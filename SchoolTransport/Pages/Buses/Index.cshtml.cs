using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Buses;

public class IndexModel : PageModel
{
    private readonly IBusService _buses;
    public IndexModel(IBusService buses) => _buses = buses;

    public IEnumerable<BusDto> Buses { get; set; } = [];

    public async Task OnGetAsync()
        => Buses = await _buses.GetAllAsync();
}
