using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class Room
{
    public string Id { get; set; } = null!;
    public string HotelId { get; set; } = null!;
    public string RoomNumber { get; set; } = null!;
    public string Type { get; set; } = null!; // Standard, Deluxe, Dormitory
    public int Capacity { get; set; }
    public string BuildingName { get; set; } = "Main Block";
    public string Floor { get; set; } = "Ground Floor";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Hotel Hotel { get; set; } = null!;
    public ICollection<RoomAllocation> Allocations { get; set; } = new List<RoomAllocation>();
}
