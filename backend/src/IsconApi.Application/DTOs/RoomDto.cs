namespace IsconApi.Application.DTOs;

public class RoomDto
{
    public string Id { get; set; } = null!;
    public string HotelId { get; set; } = null!;
    public string RoomNumber { get; set; } = null!;
    public string Type { get; set; } = null!;
    public int Capacity { get; set; }
    public string BuildingName { get; set; } = null!;
    public string Floor { get; set; } = null!;
}
