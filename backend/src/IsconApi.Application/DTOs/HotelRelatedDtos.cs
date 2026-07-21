using System;

namespace IsconApi.Application.DTOs;

public class HotelDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? ManagerName { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string? City { get; set; }
    public string? Rating { get; set; }
    public string? GstNo { get; set; }
}

public class RoomAllocationDto
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string RoomId { get; set; } = null!;
    public string AllocatedGender { get; set; } = null!;
}
