using System;

namespace IsconApi.Domain.Entities;

public class MedicalIncident
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string? YatriId { get; set; }
    public string YatriName { get; set; } = null!;
    public string Symptoms { get; set; } = null!;
    public string Treatment { get; set; } = null!;
    public string DoctorName { get; set; } = null!;
    public string Status { get; set; } = null!; // Treated, Admitted, Under Observation
    public DateOnly Date { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package? Package { get; set; }
    public Yatri? Yatri { get; set; }
}
