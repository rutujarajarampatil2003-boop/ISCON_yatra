namespace IsconApi.Domain.Entities;

public class PackageDestination
{
    public int Id { get; set; }
    public string PackageId { get; set; } = null!;
    public string Destination { get; set; } = null!;
    public int SeqOrder { get; set; }

    // Navigation property
    public Package Package { get; set; } = null!;
}
