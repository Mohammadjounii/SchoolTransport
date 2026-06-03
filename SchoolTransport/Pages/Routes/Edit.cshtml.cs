using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Routes;

public class EditModel : PageModel
{
    private readonly IRouteService _routes;
    private readonly IStopService _stops;

    public EditModel(IRouteService routes, IStopService stops)
    {
        _routes = routes;
        _stops = stops;
    }

    public RouteDto Route { get; set; } = default!;
    public SelectList AvailableStops { get; set; } = default!;

    [BindProperty]
    public RouteInput Input { get; set; } = new();

    [BindProperty]
    public AddStopInput NewStop { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);
        if (route is null) return NotFound();

        Route = route;
        Input = new RouteInput
        {
            Id = route.Id,
            Name = route.Name,
            Direction = route.Direction,
            StartTime = route.StartTime,
            EndTime = route.EndTime,
            IsActive = route.IsActive
        };
        NewStop.StopOrder = (route.Stops.Any() ? route.Stops.Max(s => s.StopOrder) : 0) + 1;

        await LoadAvailableStopsAsync(route);
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            await ReloadRouteAsync(Input.Id);
            return Page();
        }

        try
        {
            var updated = await _routes.UpdateAsync(Input.Id,
                new RouteRequest(Input.Name, Input.Direction, Input.StartTime, Input.EndTime, Input.IsActive));

            if (!updated) return NotFound();
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Input.Name), ex.Message);
            await ReloadRouteAsync(Input.Id);
            return Page();
        }

        return RedirectToPage(new { id = Input.Id });
    }

    public async Task<IActionResult> OnPostAddStopAsync(int id)
    {
        // Only validate NewStop — Input (route fields) is not part of this form.
        ModelState.Clear();
        TryValidateModel(NewStop, nameof(NewStop));

        if (!ModelState.IsValid)
        {
            await ReloadRouteAsync(id);
            return Page();
        }

        try
        {
            await _routes.AddStopAsync(id, NewStop.StopId, NewStop.StopOrder);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await ReloadRouteAsync(id);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostRemoveStopAsync(int routeId, int stopId)
    {
        try
        {
            await _routes.RemoveStopAsync(routeId, stopId);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await ReloadRouteAsync(routeId);
            return Page();
        }

        return RedirectToPage(new { id = routeId });
    }

    private async Task ReloadRouteAsync(int id)
    {
        var route = await _routes.GetByIdAsync(id);
        if (route is not null)
        {
            Route = route;
            await LoadAvailableStopsAsync(route);
        }
    }

    private async Task LoadAvailableStopsAsync(RouteDto route)
    {
        var assignedStopIds = route.Stops.Select(s => s.StopId).ToHashSet();
        var allStops = await _stops.GetAllAsync();
        var available = allStops.Where(s => !assignedStopIds.Contains(s.Id));
        AvailableStops = new SelectList(available, "Id", "Name");
    }

    public class RouteInput
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public RouteDirection Direction { get; set; }

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }

        public bool IsActive { get; set; }
    }

    public class AddStopInput
    {
        [Required]
        public int StopId { get; set; }

        [Required, Range(1, int.MaxValue, ErrorMessage = "Stop order must be at least 1.")]
        public int StopOrder { get; set; }
    }
}
