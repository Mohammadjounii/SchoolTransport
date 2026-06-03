using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Buses;

public class CreateModel : PageModel
{
    private readonly IBusService _buses;
    public CreateModel(IBusService buses) => _buses = buses;

    [BindProperty]
    public BusInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            await _buses.CreateAsync(new BusRequest(Input.PlateNumber, Input.Capacity, Input.Status));
            return RedirectToPage("Index");
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Input.PlateNumber), ex.Message);
            return Page();
        }
    }

    public class BusInput
    {
        [Required, MaxLength(20)]
        public string PlateNumber { get; set; } = string.Empty;

        [Required, Range(1, 200)]
        public int Capacity { get; set; }

        [Required]
        public BusStatus Status { get; set; } = BusStatus.Active;
    }
}
