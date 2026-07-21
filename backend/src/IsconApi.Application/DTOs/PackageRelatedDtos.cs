namespace IsconApi.Application.DTOs;

public class PackageDestinationDto
{
    public int Id { get; set; }
    public string PackageId { get; set; } = null!;
    public string Destination { get; set; } = null!;
    public int SeqOrder { get; set; }
}

public class PackageItineraryDto
{
    public int Id { get; set; }
    public string PackageId { get; set; } = null!;
    public int Day { get; set; }
    public string Destination { get; set; } = null!;
}

public class ItineraryScheduleDto
{
    public int Id { get; set; }
    public int ItineraryId { get; set; }
    public string TimeSlot { get; set; } = null!;
    public string Activity { get; set; } = null!;
    public string Type { get; set; } = null!;
}
