using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Exceptions;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Assignments;

public class CreateModel : PageModel
{
    private readonly IAssignmentService _assignments;
    private readonly IBusService _buses;
    private readonly IRouteService _routes;

    public CreateModel(IAssignmentService assignments, IBusService buses, IRouteService routes)
    {
        _assignments = assignments;
        _buses = buses;
        _routes = routes;
    }

    [BindProperty]
    public AssignInput Input { get; set; } = new();

    public SelectList AvailableBuses { get; set; } = default!;
    public SelectList AvailableRoutes { get; set; } = default!;

    public async Task OnGetAsync() => await LoadDropdownsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        try
        {
            await _assignments.CreateAsync(new AssignmentRequest(Input.BusId, Input.RouteId));
            return RedirectToPage("Index");
        }
        catch (ConflictException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(ex.ParamName ?? string.Empty, ex.Message);
        }

        await LoadDropdownsAsync();
        return Page();
    }

    private async Task LoadDropdownsAsync()
    {
        var buses = (await _buses.GetAllAsync())
            .Where(b => b.Status == BusStatus.Active)
            .OrderBy(b => b.PlateNumber);

        var routes = (await _routes.GetAllAsync())
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name);

        AvailableBuses = new SelectList(buses.Select(b => new
        {
            b.Id,
            Display = $"{b.PlateNumber} ({b.Capacity} seats)"
        }), "Id", "Display");

        AvailableRoutes = new SelectList(routes.Select(r => new
        {
            r.Id,
            Display = $"{r.Name} — {r.Direction} @ {r.StartTime:hh\\:mm}"
        }), "Id", "Display");
    }

    public class AssignInput
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a bus.")]
        public int BusId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a route.")]
        public int RouteId { get; set; }
    }
}
