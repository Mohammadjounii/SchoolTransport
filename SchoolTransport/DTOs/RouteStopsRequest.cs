namespace SchoolTransport.DTOs;

public record RouteStopsRequest(List<StopOrderItem> Stops);
public record StopOrderItem(int StopId, int StopOrder);
