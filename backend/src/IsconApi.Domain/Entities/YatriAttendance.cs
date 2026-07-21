using System;

namespace IsconApi.Domain.Entities;

public class YatriAttendance
{
    public string YatriId { get; set; } = null!;
    public string CheckpointId { get; set; } = null!;
    public bool IsPresent { get; set; } = true;
    public DateTimeOffset MarkedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public Yatri Yatri { get; set; } = null!;
}
