using System.Collections.Generic;

namespace IsconApi.Domain.Entities;

public class PackageItinerary
{
    public int Id { get; set; }
    public string PackageId { get; set; } = null!;
    public int Day { get; set; }
    public string Destination { get; set; } = null!;

    // Navigation properties
    public Package Package { get; set; } = null!;
    public ICollection<ItinerarySchedule> Schedules { get; set; } = new List<ItinerarySchedule>();
}
