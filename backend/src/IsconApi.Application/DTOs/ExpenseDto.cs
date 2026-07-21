using System;

namespace IsconApi.Application.DTOs;

public class ExpenseDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Department { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Status { get; set; } = null!;
    public string Vendor { get; set; } = null!;
    public string? Type { get; set; }
    public string? DonationFrom { get; set; }
    public string? DonatedTo { get; set; }
    public string? ThroughWhom { get; set; }
    public string? VolunteerId { get; set; }
    public string? PayeeYatriId { get; set; }
}
