using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Students;

public class ResolveModel : PageModel
{
    private readonly IStudentService _students;
    private readonly IRouteService _routes;

    public ResolveModel(IStudentService students, IRouteService routes)
    {
        _students = students;
        _routes = routes;
    }

    public IEnumerable<StudentDto> FlaggedStudents { get; set; } = [];
    public SelectList ActiveRoutes { get; set; } = default!;

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        FlaggedStudents = await _students.GetNeedingResolutionAsync();
        await LoadRoutesAsync();
    }

    public async Task<IActionResult> OnPostResolveAsync(int studentId, int routeId)
    {
        if (routeId <= 0)
        {
            FlaggedStudents = await _students.GetNeedingResolutionAsync();
            await LoadRoutesAsync();
            ModelState.AddModelError(string.Empty, "Please select a route before saving.");
            return Page();
        }

        try
        {
            await _students.ResolveAsync(studentId, routeId);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            FlaggedStudents = await _students.GetNeedingResolutionAsync();
            await LoadRoutesAsync();
            ModelState.AddModelError(string.Empty, ex.Message);
            return Page();
        }

        SuccessMessage = "Student assigned successfully.";
        return RedirectToPage();
    }

    private async Task LoadRoutesAsync()
    {
        var routes = (await _routes.GetAllAsync())
            .Where(r => r.IsActive)
            .OrderBy(r => r.Name)
            .Select(r => new
            {
                r.Id,
                Display = $"{r.Name} — {r.Direction} @ {r.StartTime:hh\\:mm}"
            });

        ActiveRoutes = new SelectList(routes, "Id", "Display");
    }
}
