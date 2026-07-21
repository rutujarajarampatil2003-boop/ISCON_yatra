namespace IsconApi.Domain.Entities;

public class YatriSeat
{
    public string YatriId { get; set; } = null!;
    public string VehicleTripId { get; set; } = null!;
    public int SeatNumber { get; set; }

    // Navigation properties
    public Yatri Yatri { get; set; } = null!;
    public VehicleTrip VehicleTrip { get; set; } = null!;
}
