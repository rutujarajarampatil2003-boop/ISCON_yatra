using System;

namespace IsconApi.Domain.Entities;

public class Volunteer
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string AssignedDepartment { get; set; } = null!; // Food, Accommodation, Transport, Religious, Medical, General
    public string Shift { get; set; } = null!; // Morning (6 AM - 2 PM), Evening (2 PM - 10 PM), Night (10 PM - 6 AM)
    public string DutyLocation { get; set; } = null!;
    public string Status { get; set; } = null!; // On Duty, Off Duty
    public string? YatriId { get; set; }
    public decimal? AdvanceAmount { get; set; } = 0;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package? Package { get; set; }
    public Yatri? Yatri { get; set; }
}
