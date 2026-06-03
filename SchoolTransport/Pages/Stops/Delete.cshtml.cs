using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Stops;

public class DeleteModel : PageModel
{
    private readonly IStopService _stops;
    public DeleteModel(IStopService stops) => _stops = stops;

    public StopDto Stop { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var stop = await _stops.GetByIdAsync(id);
        if (stop is null) return NotFound();

        Stop = stop;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var deleted = await _stops.DeleteAsync(id);
        if (!deleted) return NotFound();

        return RedirectToPage("Index");
    }
}
