using System;
using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class RoomAllocation
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string RoomId { get; set; } = null!;
    public string AllocatedGender { get; set; } = null!; // Male, Female, Family, Any
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation properties
    public Package Package { get; set; } = null!;
    public Room Room { get; set; } = null!;
    public ICollection<YatriBed> Beds { get; set; } = new List<YatriBed>();
}
