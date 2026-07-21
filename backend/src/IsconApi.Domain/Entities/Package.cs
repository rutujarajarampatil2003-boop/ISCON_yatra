using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class Package
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal CostPerPerson { get; set; }
    public string Status { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public ICollection<PackageDestination> Destinations { get; set; } = new List<PackageDestination>();
    public ICollection<PackageItinerary> Itineraries { get; set; } = new List<PackageItinerary>();
    public ICollection<Yatri> Yatris { get; set; } = new List<Yatri>();
    public ICollection<RoomAllocation> RoomAllocations { get; set; } = new List<RoomAllocation>();
    public ICollection<VehicleTrip> VehicleTrips { get; set; } = new List<VehicleTrip>();
    public ICollection<YatriGroup> YatriGroups { get; set; } = new List<YatriGroup>();
    public ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public ICollection<Income> Incomes { get; set; } = new List<Income>();
    public ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    public ICollection<MedicalIncident> MedicalIncidents { get; set; } = new List<MedicalIncident>();
    public ICollection<Volunteer> Volunteers { get; set; } = new List<Volunteer>();
}
