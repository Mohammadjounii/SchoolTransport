using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Exceptions;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Assignments;

public class IndexModel : PageModel
{
    private readonly IAssignmentService _assignments;
    public IndexModel(IAssignmentService assignments) => _assignments = assignments;

    public IEnumerable<AssignmentDto> Assignments { get; set; } = [];

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
        => Assignments = await _assignments.GetAllAsync(activeOnly: true);

    public async Task<IActionResult> OnPostDeactivateAsync(int id)
    {
        try
        {
            await _assignments.DeactivateAsync(id);
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
        }

        return RedirectToPage();
    }
}
