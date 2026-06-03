using Microsoft.AspNetCore.Mvc.RazorPages;
using SchoolTransport.DTOs;
using SchoolTransport.Services.Interfaces;

namespace SchoolTransport.Pages.Routes;

public class IndexModel : PageModel
{
    private readonly IRouteService _routes;
    public IndexModel(IRouteService routes) => _routes = routes;

    public IEnumerable<RouteDto> Routes { get; set; } = [];

    public async Task OnGetAsync()
        => Routes = await _routes.GetAllAsync();
}
