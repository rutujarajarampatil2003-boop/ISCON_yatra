using System;
using System.Collections.Generic;

namespace IsconApi.Application.DTOs;

public class YatriDto
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string Gender { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string BookingType { get; set; } = null!;
    public string IdType { get; set; } = null!;
    public string IdNumber { get; set; } = null!;
    public string? Address { get; set; }
    public EmergencyContactDto EmergencyContact { get; set; } = new();
    public string PaymentStatus { get; set; } = null!;
    public decimal AmountPaid { get; set; }
    public decimal TotalAmount { get; set; }
    public string? BusAllocated { get; set; }
    public string? RoomAllocated { get; set; }
    public bool CheckedIn { get; set; }
    public bool CheckedOut { get; set; }
    public string? Relationship { get; set; }
    public string? RoomCostMode { get; set; }
    public decimal? RoomCharges { get; set; }
    public string? GroupId { get; set; }
    public bool? IsGroupLeader { get; set; }
    public string? InitiatedName { get; set; }
    public List<string> MedicalConditions { get; set; } = new();
    public string? BloodGroup { get; set; }
    public string? RiskLevel { get; set; }
}

public class EmergencyContactDto
{
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Relation { get; set; } = string.Empty;
}
