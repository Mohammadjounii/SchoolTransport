using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Stops;

public class EditModel : PageModel
{
    private readonly IStopService _stops;
    public EditModel(IStopService stops) => _stops = stops;

    [BindProperty]
    public StopInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var stop = await _stops.GetByIdAsync(id);
        if (stop is null) return NotFound();

        Input = new StopInput
        {
            Id = stop.Id,
            Name = stop.Name,
            Address = stop.Address,
            Latitude = stop.Latitude,
            Longitude = stop.Longitude
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var updated = await _stops.UpdateAsync(Input.Id, new StopRequest(Input.Name, Input.Address, Input.Latitude, Input.Longitude));
        if (!updated) return NotFound();

        return RedirectToPage("Index");
    }

    public class StopInput
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [Range(-90, 90)]
        public decimal Latitude { get; set; }

        [Range(-180, 180)]
        public decimal Longitude { get; set; }
    }
}
