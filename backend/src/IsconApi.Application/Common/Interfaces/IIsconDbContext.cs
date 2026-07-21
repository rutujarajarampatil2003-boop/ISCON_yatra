using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IsconApi.Domain.Entities;

namespace IsconApi.Application.Common.Interfaces;

public interface IIsconDbContext
{
    DbSet<Package> Packages { get; }
    DbSet<PackageDestination> PackageDestinations { get; }
    DbSet<PackageItinerary> PackageItineraries { get; }
    DbSet<ItinerarySchedule> ItinerarySchedules { get; }
    DbSet<Yatri> Yatris { get; }
    DbSet<FamilyMember> FamilyMembers { get; }
    DbSet<YatriGroup> YatriGroups { get; }
    DbSet<YatriPayment> YatriPayments { get; }
    DbSet<YatriAttendance> YatriAttendances { get; }
    DbSet<Vehicle> Vehicles { get; }
    DbSet<VehicleTrip> VehicleTrips { get; }
    DbSet<YatriSeat> YatriSeats { get; }
    DbSet<Hotel> Hotels { get; }
    DbSet<Room> Rooms { get; }
    DbSet<RoomAllocation> RoomAllocations { get; }
    DbSet<YatriBed> YatriBeds { get; }
    DbSet<Expense> Expenses { get; }
    DbSet<Income> Incomes { get; }
    DbSet<Announcement> Announcements { get; }
    DbSet<MedicalIncident> MedicalIncidents { get; }
    DbSet<Volunteer> Volunteers { get; }
    DbSet<LostAndFound> LostAndFounds { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
