namespace IsconApi.Domain.Entities;

public class YatriBed
{
    public string YatriId { get; set; } = null!;
    public string RoomAllocationId { get; set; } = null!;
    public int BedIndex { get; set; }

    // Navigation properties
    public Yatri Yatri { get; set; } = null!;
    public RoomAllocation RoomAllocation { get; set; } = null!;
}
