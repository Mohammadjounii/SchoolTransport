using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Students;

public class IndexModel : PageModel
{
    private readonly IStudentService _students;
    public IndexModel(IStudentService students) => _students = students;

    public IEnumerable<StudentDto> Students { get; set; } = [];
    public int NeedsResolutionCount { get; set; }

    [TempData]
    public string? SuccessMessage { get; set; }

    public async Task OnGetAsync()
    {
        Students = await _students.GetAllAsync();
        NeedsResolutionCount = Students.Count(s => s.NeedsResolution);
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _students.DeleteAsync(id);
        return RedirectToPage();
    }
}
