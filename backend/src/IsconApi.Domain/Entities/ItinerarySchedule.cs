namespace IsconApi.Domain.Entities;

public class ItinerarySchedule
{
    public int Id { get; set; }
    public int ItineraryId { get; set; }
    public string TimeSlot { get; set; } = null!;
    public string Activity { get; set; } = null!;
    public string Type { get; set; } = null!; // Temple, Darshan, Lecture, Bhajan, Food, Travel, Rest

    // Navigation property
    public PackageItinerary Itinerary { get; set; } = null!;
}
