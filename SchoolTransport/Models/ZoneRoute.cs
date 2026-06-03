namespace SchoolTransport.Models;

public class ZoneRoute
{
    public int ZoneId { get; set; }
    public Zone Zone { get; set; } = null!;

    public int RouteId { get; set; }
    public Route Route { get; set; } = null!;
}
