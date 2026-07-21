using System;

namespace IsconApi.Domain.Entities;

public class Expense
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Department { get; set; } = null!; // Food, Accommodation, Transport, Religious, Medical, Volunteer, General
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Status { get; set; } = null!; // Pending, Approved
    public string Vendor { get; set; } = null!;
    public string? Type { get; set; } = "expense";
    public string? DonationFrom { get; set; } = string.Empty;
    public string? DonatedTo { get; set; } = string.Empty;
    public string? ThroughWhom { get; set; }
    public string? VolunteerId { get; set; }
    public string? PayeeYatriId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public Package? Package { get; set; }
}
