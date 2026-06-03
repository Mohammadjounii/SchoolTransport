using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Buses;

public class EditModel : PageModel
{
    private readonly IBusService _buses;
    public EditModel(IBusService buses) => _buses = buses;

    [BindProperty]
    public BusInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var bus = await _buses.GetByIdAsync(id);
        if (bus is null) return NotFound();

        Input = new BusInput
        {
            Id = bus.Id,
            PlateNumber = bus.PlateNumber,
            Capacity = bus.Capacity,
            Status = bus.Status
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            var updated = await _buses.UpdateAsync(Input.Id,
                new BusRequest(Input.PlateNumber, Input.Capacity, Input.Status));

            if (!updated) return NotFound();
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
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string PlateNumber { get; set; } = string.Empty;

        [Required, Range(1, 200)]
        public int Capacity { get; set; }

        [Required]
        public BusStatus Status { get; set; }
    }
}
