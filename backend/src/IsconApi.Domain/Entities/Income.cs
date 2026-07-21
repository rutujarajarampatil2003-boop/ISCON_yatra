using System;

namespace IsconApi.Domain.Entities;

public class Income
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Type { get; set; } = null!;
    public string ReceivedFrom { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Mode { get; set; } = null!;
    public string? Description { get; set; } = string.Empty;
    public string? LinkedYatriId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public Package? Package { get; set; }
}
