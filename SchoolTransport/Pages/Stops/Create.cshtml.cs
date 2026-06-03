using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Stops;

public class CreateModel : PageModel
{
    private readonly IStopService _stops;
    public CreateModel(IStopService stops) => _stops = stops;

    [BindProperty]
    public StopInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        await _stops.CreateAsync(new StopRequest(Input.Name, Input.Address, Input.Latitude, Input.Longitude));
        return RedirectToPage("Index");
    }

    public class StopInput
    {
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
