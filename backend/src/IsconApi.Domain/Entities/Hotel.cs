using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class Hotel
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? ManagerName { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
    public string? Address { get; set; } = string.Empty;
    public string? Email { get; set; } = string.Empty;
    public string? City { get; set; } = string.Empty;
    public string? Rating { get; set; } = "Ashram";
    public string? GstNo { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
