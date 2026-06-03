using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Buses;

public class DeleteModel : PageModel
{
    private readonly IBusService _buses;
    public DeleteModel(IBusService buses) => _buses = buses;

    public BusDto Bus { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var bus = await _buses.GetByIdAsync(id);
        if (bus is null) return NotFound();

        Bus = bus;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var deleted = await _buses.DeleteAsync(id);
        if (!deleted) return NotFound();

        return RedirectToPage("Index");
    }
}
