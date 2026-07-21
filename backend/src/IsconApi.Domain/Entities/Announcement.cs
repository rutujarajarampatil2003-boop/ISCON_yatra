using System;

namespace IsconApi.Domain.Entities;

public class Announcement
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTimeOffset Time { get; set; }
    public string Priority { get; set; } = null!; // Normal, Urgent
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public Package? Package { get; set; }
}
