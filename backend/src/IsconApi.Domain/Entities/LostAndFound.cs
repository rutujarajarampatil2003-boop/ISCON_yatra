using System;

namespace IsconApi.Domain.Entities;

public class LostAndFound
{
    public string Id { get; set; } = null!;
    public string ItemName { get; set; } = null!;
    public string? Description { get; set; } = string.Empty;
    public string? Category { get; set; } = string.Empty;
    public string? YatriId { get; set; }
    public string? YatriName { get; set; } = string.Empty;
    public string? YatriPhone { get; set; } = string.Empty;
    public string Status { get; set; } = null!; // Lost, Found, Claimed
    public DateOnly ReportedDate { get; set; }
    public string? Location { get; set; } = string.Empty;
    public string? ClaimedBy { get; set; } = string.Empty;

    // Navigation property
    public Yatri? Yatri { get; set; }
}
