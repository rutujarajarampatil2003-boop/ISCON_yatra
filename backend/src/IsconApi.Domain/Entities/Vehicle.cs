using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class Vehicle
{
    public string Id { get; set; } = null!;
    public string Type { get; set; } = null!; // Bus, Train, Flight, Taxi
    public string Name { get; set; } = null!;
    public string NumberPlate { get; set; } = null!;
    public int Capacity { get; set; }
    public string DriverName { get; set; } = null!;
    public string DriverPhone { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public ICollection<VehicleTrip> Trips { get; set; } = new List<VehicleTrip>();
}
