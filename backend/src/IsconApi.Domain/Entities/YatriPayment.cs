using System;

namespace IsconApi.Domain.Entities;

public class YatriPayment
{
    public int Id { get; set; }
    public string YatriId { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Time { get; set; } = null!;
    public string Method { get; set; } = null!;
    public string? Remarks { get; set; } = string.Empty;

    // Navigation property
    public Yatri Yatri { get; set; } = null!;
}
