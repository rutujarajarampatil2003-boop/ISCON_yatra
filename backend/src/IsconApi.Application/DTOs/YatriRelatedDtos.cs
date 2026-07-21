using System;

namespace IsconApi.Application.DTOs;

public class FamilyMemberDto
{
    public int Id { get; set; }
    public string YatriId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string Gender { get; set; } = null!;
    public string Relationship { get; set; } = null!;
    public decimal? AmountPaid { get; set; }
}

public class YatriGroupDto
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string GroupName { get; set; } = null!;
    public string? GroupColor { get; set; }
    public string? LeaderYatriId { get; set; }
}

public class YatriPaymentDto
{
    public int Id { get; set; }
    public string YatriId { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
    public string Time { get; set; } = null!;
    public string Method { get; set; } = null!;
    public string? Remarks { get; set; }
}

public class YatriAttendanceDto
{
    public string YatriId { get; set; } = null!;
    public string CheckpointId { get; set; } = null!;
    public bool IsPresent { get; set; }
    public DateTimeOffset MarkedAt { get; set; }
}

public class YatriSeatDto
{
    public string YatriId { get; set; } = null!;
    public string VehicleTripId { get; set; } = null!;
    public int SeatNumber { get; set; }
}

public class YatriBedDto
{
    public string YatriId { get; set; } = null!;
    public string RoomAllocationId { get; set; } = null!;
    public int BedIndex { get; set; }
}
