using System;

namespace IsconApi.Application.DTOs;

public class AnnouncementDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
    public DateTimeOffset Time { get; set; }
    public string Priority { get; set; } = null!;
}

public class IncomeDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Type { get; set; } = null!;
    public string ReceivedFrom { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Mode { get; set; } = null!;
    public string? Description { get; set; }
    public string? LinkedYatriId { get; set; }
}

public class MedicalIncidentDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string? YatriId { get; set; }
    public string YatriName { get; set; } = null!;
    public string Symptoms { get; set; } = null!;
    public string Treatment { get; set; } = null!;
    public string DoctorName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateOnly Date { get; set; }
}

public class VolunteerDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string AssignedDepartment { get; set; } = null!;
    public string Shift { get; set; } = null!;
    public string DutyLocation { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string? YatriId { get; set; }
    public decimal? AdvanceAmount { get; set; }
}

public class LostAndFoundDto
{
    public string Id { get; set; } = null!;
    public string ItemName { get; set; } = null!;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? YatriId { get; set; }
    public string? YatriName { get; set; }
    public string? YatriPhone { get; set; }
    public string Status { get; set; } = null!;
    public DateOnly ReportedDate { get; set; }
    public string? Location { get; set; }
    public string? ClaimedBy { get; set; }
}
