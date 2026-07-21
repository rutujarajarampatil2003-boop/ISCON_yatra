using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class VehicleTrip
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string VehicleId { get; set; } = null!;
    public string Route { get; set; } = null!;
    public string? CurrentLocation { get; set; }
    public int? EtaMinutes { get; set; }
    public string? TransitStatus { get; set; } // On Time, Delayed, Departed, Arrived
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package Package { get; set; } = null!;
    public Vehicle Vehicle { get; set; } = null!;
    public ICollection<YatriSeat> Seats { get; set; } = new List<YatriSeat>();
}
