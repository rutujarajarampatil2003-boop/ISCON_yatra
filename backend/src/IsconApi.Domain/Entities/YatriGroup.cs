using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class YatriGroup
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string GroupName { get; set; } = null!;
    public string? GroupColor { get; set; } = string.Empty;
    public string? LeaderYatriId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package Package { get; set; } = null!;
    public ICollection<Yatri> Members { get; set; } = new List<Yatri>();
}
