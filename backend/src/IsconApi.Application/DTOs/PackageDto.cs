using System;

namespace IsconApi.Application.DTOs;

public class PackageDto
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal CostPerPerson { get; set; }
    public string Status { get; set; } = null!;
}
