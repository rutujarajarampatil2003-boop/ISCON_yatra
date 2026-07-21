using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class Yatri
{
    public string Id { get; set; } = null!;
    public string? PackageId { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string Gender { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string BookingType { get; set; } = null!; // Individual, Family, Group
    public string IdType { get; set; } = null!;
    public string IdNumber { get; set; } = null!;
    public string? Address { get; set; } = string.Empty;
    
    // JSONB column, owned type in EF Core
    public EmergencyContact EmergencyContact { get; set; } = new();

    public string PaymentStatus { get; set; } = null!; // Pending, Partial, Paid
    public decimal AmountPaid { get; set; }
    public decimal TotalAmount { get; set; }
    public string? BusAllocated { get; set; }
    public string? RoomAllocated { get; set; }
    public bool CheckedIn { get; set; }
    public bool CheckedOut { get; set; }
    public string? Relationship { get; set; } = string.Empty;
    public string? RoomCostMode { get; set; } = "Included";
    public decimal? RoomCharges { get; set; } = 0;
    public string? GroupId { get; set; }
    public bool? IsGroupLeader { get; set; } = false;
    public string? InitiatedName { get; set; } = string.Empty;

    // PostgreSQL string array mapping
    public List<string> MedicalConditions { get; set; } = new();
    public string? BloodGroup { get; set; } = string.Empty;
    public string? RiskLevel { get; set; } = "Low";

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package? Package { get; set; }
    public YatriGroup? Group { get; set; }
    public ICollection<FamilyMember> FamilyMembers { get; set; } = new List<FamilyMember>();
    public ICollection<YatriPayment> Payments { get; set; } = new List<YatriPayment>();
    public ICollection<YatriAttendance> AttendanceCheckpoints { get; set; } = new List<YatriAttendance>();
    public ICollection<YatriSeat> Seats { get; set; } = new List<YatriSeat>();
    public ICollection<YatriBed> Beds { get; set; } = new List<YatriBed>();
    public ICollection<Volunteer> VolunteeredDepartments { get; set; } = new List<Volunteer>();
}
