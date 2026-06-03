using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Enums;
using SchoolTransport.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SchoolTransport.Pages.Routes;

public class CreateModel : PageModel
{
    private readonly IRouteService _routes;
    public CreateModel(IRouteService routes) => _routes = routes;

    [BindProperty]
    public RouteInput Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            var created = await _routes.CreateAsync(
                new RouteRequest(Input.Name, Input.Direction, Input.StartTime, Input.EndTime));
            return RedirectToPage("Edit", new { id = created.Id });
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Input.Name), ex.Message);
            return Page();
        }
    }

    public class RouteInput
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public RouteDirection Direction { get; set; } = RouteDirection.Morning;

        [Required]
        public TimeOnly StartTime { get; set; }

        [Required]
        public TimeOnly EndTime { get; set; }
    }
}
