namespace IsconApi.Application.DTOs;

public class VehicleDto
{
    public string Id { get; set; } = null!;
    public string Type { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string NumberPlate { get; set; } = null!;
    public int Capacity { get; set; }
    public string DriverName { get; set; } = null!;
    public string DriverPhone { get; set; } = null!;
}

public class VehicleTripDto
{
    public string Id { get; set; } = null!;
    public string PackageId { get; set; } = null!;
    public string VehicleId { get; set; } = null!;
    public string Route { get; set; } = null!;
    public string? CurrentLocation { get; set; }
    public int? EtaMinutes { get; set; }
    public string? TransitStatus { get; set; }
}
