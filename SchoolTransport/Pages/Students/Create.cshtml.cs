using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Students;

public class CreateModel : PageModel
{
    private readonly IStudentService _students;
    private readonly IZoneService _zones;

    public CreateModel(IStudentService students, IZoneService zones)
    {
        _students = students;
        _zones = zones;
    }

    [BindProperty]
    public StudentInput Input { get; set; } = new();

    public SelectList Zones { get; set; } = default!;

    public async Task OnGetAsync() => await LoadZonesAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadZonesAsync();
            return Page();
        }

        StudentDto created;
        try
        {
            created = await _students.CreateAsync(
                new StudentRequest(Input.FullName, Input.Address, Input.ZoneId));
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
            await LoadZonesAsync();
            return Page();
        }

        if (created.NeedsResolution)
        {
            TempData["Warning"] =
                $"{created.FullName} was added but could not be auto-assigned to a route. " +
                $"Go to the Resolve page to assign a route manually.";
        }

        return RedirectToPage("Index");
    }

    private async Task LoadZonesAsync()
    {
        var zones = await _zones.GetAllAsync();
        Zones = new SelectList(zones, "Id", "Name");
    }

    public class StudentInput
    {
        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(300)]
        public string Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Please select a zone.")]
        public int ZoneId { get; set; }
    }
}
