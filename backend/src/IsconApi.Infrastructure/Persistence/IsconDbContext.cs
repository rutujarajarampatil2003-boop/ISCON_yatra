using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IsconApi.Application.Common.Interfaces;
using IsconApi.Domain.Entities;

namespace IsconApi.Infrastructure.Persistence;

public class IsconDbContext : DbContext, IIsconDbContext
{
    public IsconDbContext(DbContextOptions<IsconDbContext> options) : base(options)
    {
    }

    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageDestination> PackageDestinations => Set<PackageDestination>();
    public DbSet<PackageItinerary> PackageItineraries => Set<PackageItinerary>();
    public DbSet<ItinerarySchedule> ItinerarySchedules => Set<ItinerarySchedule>();
    public DbSet<Yatri> Yatris => Set<Yatri>();
    public DbSet<FamilyMember> FamilyMembers => Set<FamilyMember>();
    public DbSet<YatriGroup> YatriGroups => Set<YatriGroup>();
    public DbSet<YatriPayment> YatriPayments => Set<YatriPayment>();
    public DbSet<YatriAttendance> YatriAttendances => Set<YatriAttendance>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleTrip> VehicleTrips => Set<VehicleTrip>();
    public DbSet<YatriSeat> YatriSeats => Set<YatriSeat>();
    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomAllocation> RoomAllocations => Set<RoomAllocation>();
    public DbSet<YatriBed> YatriBeds => Set<YatriBed>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<MedicalIncident> MedicalIncidents => Set<MedicalIncident>();
    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<LostAndFound> LostAndFounds => Set<LostAndFound>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SanitizeEntities();
        return base.SaveChangesAsync(cancellationToken);
    }

    private static string NormalizeVolunteerDepartment(string? dept)
    {
        if (string.IsNullOrWhiteSpace(dept)) return "General";
        var d = dept.Trim();
        if (d.Equals("Food", StringComparison.OrdinalIgnoreCase) || d.Contains("Prasadam", StringComparison.OrdinalIgnoreCase) || d.Contains("Food", StringComparison.OrdinalIgnoreCase)) return "Food";
        if (d.Equals("Accommodation", StringComparison.OrdinalIgnoreCase) || d.Contains("Hotel", StringComparison.OrdinalIgnoreCase) || d.Contains("Room", StringComparison.OrdinalIgnoreCase) || d.Contains("Ashram", StringComparison.OrdinalIgnoreCase)) return "Accommodation";
        if (d.Equals("Transport", StringComparison.OrdinalIgnoreCase) || d.Contains("Bus", StringComparison.OrdinalIgnoreCase) || d.Contains("Guide", StringComparison.OrdinalIgnoreCase) || d.Contains("Transport", StringComparison.OrdinalIgnoreCase)) return "Transport";
        if (d.Equals("Religious", StringComparison.OrdinalIgnoreCase) || d.Contains("Darshan", StringComparison.OrdinalIgnoreCase) || d.Contains("Pooja", StringComparison.OrdinalIgnoreCase) || d.Contains("Religious", StringComparison.OrdinalIgnoreCase)) return "Religious";
        if (d.Equals("Medical", StringComparison.OrdinalIgnoreCase) || d.Contains("Doctor", StringComparison.OrdinalIgnoreCase) || d.Contains("Medical", StringComparison.OrdinalIgnoreCase)) return "Medical";
        return "General";
    }

    private static string NormalizeVolunteerStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return "On Duty";
        if (status.Equals("On Duty", StringComparison.OrdinalIgnoreCase)) return "On Duty";
        return "Off Duty";
    }

    private static string NormalizeExpenseDepartment(string? dept)
    {
        if (string.IsNullOrWhiteSpace(dept)) return "General";
        var d = dept.Trim();
        if (d.Equals("Food", StringComparison.OrdinalIgnoreCase) || d.Contains("Food", StringComparison.OrdinalIgnoreCase) || d.Contains("Prasadam", StringComparison.OrdinalIgnoreCase)) return "Food";
        if (d.Equals("Accommodation", StringComparison.OrdinalIgnoreCase) || d.Contains("Hotel", StringComparison.OrdinalIgnoreCase) || d.Contains("Room", StringComparison.OrdinalIgnoreCase)) return "Accommodation";
        if (d.Equals("Transport", StringComparison.OrdinalIgnoreCase) || d.Contains("Bus", StringComparison.OrdinalIgnoreCase) || d.Contains("Transport", StringComparison.OrdinalIgnoreCase)) return "Transport";
        if (d.Equals("Religious", StringComparison.OrdinalIgnoreCase) || d.Contains("Religious", StringComparison.OrdinalIgnoreCase) || d.Contains("Pooja", StringComparison.OrdinalIgnoreCase)) return "Religious";
        if (d.Equals("Medical", StringComparison.OrdinalIgnoreCase) || d.Contains("Medical", StringComparison.OrdinalIgnoreCase)) return "Medical";
        if (d.Equals("Volunteer", StringComparison.OrdinalIgnoreCase) || d.Contains("Volunteer", StringComparison.OrdinalIgnoreCase)) return "Volunteer";
        return "General";
    }

    private void SanitizeEntities()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            // Sanitize string properties: empty or whitespace strings on nullable foreign keys or fields should be null
            foreach (var prop in entry.Properties)
            {
                if (prop.Metadata.ClrType == typeof(string) && prop.CurrentValue is string strVal)
                {
                    if (string.IsNullOrWhiteSpace(strVal) && prop.Metadata.IsNullable)
                    {
                        prop.CurrentValue = null;
                    }
                }
            }

            // Entity specific checks
            if (entry.Entity is Yatri yatri)
            {
                yatri.EmergencyContact ??= new EmergencyContact();
                if (string.IsNullOrWhiteSpace(yatri.PackageId)) yatri.PackageId = null;
                if (string.IsNullOrWhiteSpace(yatri.GroupId)) yatri.GroupId = null;
            }
            else if (entry.Entity is Income income)
            {
                if (string.IsNullOrWhiteSpace(income.PackageId)) income.PackageId = null;
                if (string.IsNullOrWhiteSpace(income.LinkedYatriId)) income.LinkedYatriId = null;
            }
            else if (entry.Entity is Expense expense)
            {
                expense.Department = NormalizeExpenseDepartment(expense.Department);
                if (string.IsNullOrWhiteSpace(expense.PackageId)) expense.PackageId = null;
                if (string.IsNullOrWhiteSpace(expense.VolunteerId)) expense.VolunteerId = null;
                if (string.IsNullOrWhiteSpace(expense.PayeeYatriId)) expense.PayeeYatriId = null;
                if (string.IsNullOrWhiteSpace(expense.ThroughWhom)) expense.ThroughWhom = null;
            }
            else if (entry.Entity is Volunteer volunteer)
            {
                volunteer.AssignedDepartment = NormalizeVolunteerDepartment(volunteer.AssignedDepartment);
                volunteer.Status = NormalizeVolunteerStatus(volunteer.Status);
                if (string.IsNullOrWhiteSpace(volunteer.PackageId)) volunteer.PackageId = null;
                if (string.IsNullOrWhiteSpace(volunteer.YatriId)) volunteer.YatriId = null;
            }
            else if (entry.Entity is MedicalIncident incident)
            {
                if (string.IsNullOrWhiteSpace(incident.PackageId)) incident.PackageId = null;
                if (string.IsNullOrWhiteSpace(incident.YatriId)) incident.YatriId = null;
            }
            else if (entry.Entity is Announcement announcement)
            {
                if (string.IsNullOrWhiteSpace(announcement.PackageId)) announcement.PackageId = null;
            }
            else if (entry.Entity is LostAndFound lf)
            {
                if (string.IsNullOrWhiteSpace(lf.YatriId)) lf.YatriId = null;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Packages
        modelBuilder.Entity<Package>(entity =>
        {
            entity.ToTable("packages");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.CostPerPerson).HasColumnName("cost_per_person").HasPrecision(10, 2);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");
        });

        // 2. PackageDestinations
        modelBuilder.Entity<PackageDestination>(entity =>
        {
            entity.ToTable("package_destinations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Destination).HasColumnName("destination").HasMaxLength(255);
            entity.Property(e => e.SeqOrder).HasColumnName("seq_order");

            entity.HasIndex(e => new { e.PackageId, e.Destination }).IsUnique();

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Destinations)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 3. PackageItinerary
        modelBuilder.Entity<PackageItinerary>(entity =>
        {
            entity.ToTable("package_itinerary");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Day).HasColumnName("day");
            entity.Property(e => e.Destination).HasColumnName("destination").HasMaxLength(255);

            entity.HasIndex(e => new { e.PackageId, e.Day }).IsUnique();

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Itineraries)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 4. ItinerarySchedule
        modelBuilder.Entity<ItinerarySchedule>(entity =>
        {
            entity.ToTable("itinerary_schedule");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(e => e.ItineraryId).HasColumnName("itinerary_id");
            entity.Property(e => e.TimeSlot).HasColumnName("time_slot").HasMaxLength(20);
            entity.Property(e => e.Activity).HasColumnName("activity");
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(20);

            entity.HasOne(d => d.Itinerary)
                .WithMany(i => i.Schedules)
                .HasForeignKey(d => d.ItineraryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 5. Yatris
        modelBuilder.Entity<Yatri>(entity =>
        {
            entity.ToTable("yatris");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Gender).HasColumnName("gender").HasMaxLength(10);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
            entity.Property(e => e.BookingType).HasColumnName("booking_type").HasMaxLength(20);
            entity.Property(e => e.IdType).HasColumnName("id_type").HasMaxLength(50);
            entity.Property(e => e.IdNumber).HasColumnName("id_number").HasMaxLength(50);
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(500).HasDefaultValue("");
            
            // JSONB owned type mapped to 'emergency_contact' column
            entity.OwnsOne(e => e.EmergencyContact, cb =>
            {
                cb.ToJson("emergency_contact");
                cb.Property(p => p.Name).HasJsonPropertyName("name");
                cb.Property(p => p.Phone).HasJsonPropertyName("phone");
                cb.Property(p => p.Relation).HasJsonPropertyName("relation");
            });
            entity.Navigation(e => e.EmergencyContact).IsRequired();

            entity.Property(e => e.PaymentStatus).HasColumnName("payment_status").HasMaxLength(20);
            entity.Property(e => e.AmountPaid).HasColumnName("amount_paid").HasPrecision(10, 2).HasDefaultValue(0m);
            entity.Property(e => e.TotalAmount).HasColumnName("total_amount").HasPrecision(10, 2).HasDefaultValue(0m);
            entity.Property(e => e.BusAllocated).HasColumnName("bus_allocated").HasMaxLength(50);
            entity.Property(e => e.RoomAllocated).HasColumnName("room_allocated").HasMaxLength(50);
            entity.Property(e => e.CheckedIn).HasColumnName("checked_in").HasDefaultValue(false);
            entity.Property(e => e.CheckedOut).HasColumnName("checked_out").HasDefaultValue(false);
            entity.Property(e => e.Relationship).HasColumnName("relationship").HasMaxLength(200).HasDefaultValue("");
            entity.Property(e => e.RoomCostMode).HasColumnName("room_cost_mode").HasMaxLength(50).HasDefaultValue("Included");
            entity.Property(e => e.RoomCharges).HasColumnName("room_charges").HasPrecision(10, 2).HasDefaultValue(0m);
            entity.Property(e => e.GroupId).HasColumnName("group_id").HasMaxLength(50);
            entity.Property(e => e.IsGroupLeader).HasColumnName("is_group_leader").HasDefaultValue(false);
            entity.Property(e => e.InitiatedName).HasColumnName("initiated_name").HasMaxLength(255).HasDefaultValue("");
            
            // PostgreSQL string array mapping
            entity.Property(e => e.MedicalConditions).HasColumnName("medical_conditions").HasColumnType("text[]");
            entity.Property(e => e.BloodGroup).HasColumnName("blood_group").HasMaxLength(20).HasDefaultValue("");
            entity.Property(e => e.RiskLevel).HasColumnName("risk_level").HasMaxLength(20).HasDefaultValue("Low");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Yatris)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 6. FamilyMembers
        modelBuilder.Entity<FamilyMember>(entity =>
        {
            entity.ToTable("family_members");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.Gender).HasColumnName("gender").HasMaxLength(10);
            entity.Property(e => e.Relationship).HasColumnName("relationship").HasMaxLength(100);
            entity.Property(e => e.AmountPaid).HasColumnName("amount_paid").HasPrecision(10, 2).HasDefaultValue(0m);

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.FamilyMembers)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 7. Hotels
        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.ToTable("hotels");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(200);
            entity.Property(e => e.ManagerName).HasColumnName("manager_name").HasMaxLength(200).HasDefaultValue("");
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(50).HasDefaultValue("");
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(500).HasDefaultValue("");
            entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(200).HasDefaultValue("");
            entity.Property(e => e.City).HasColumnName("city").HasMaxLength(200).HasDefaultValue("");
            entity.Property(e => e.Rating).HasColumnName("rating").HasMaxLength(50).HasDefaultValue("Ashram");
            entity.Property(e => e.GstNo).HasColumnName("gst_no").HasMaxLength(100).HasDefaultValue("");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");
        });

        // 8. Rooms
        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("rooms");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.HotelId).HasColumnName("hotel_id").HasMaxLength(50);
            entity.Property(e => e.RoomNumber).HasColumnName("room_number").HasMaxLength(20);
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(20);
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.BuildingName).HasColumnName("building_name").HasMaxLength(100).HasDefaultValue("Main Block");
            entity.Property(e => e.Floor).HasColumnName("floor").HasMaxLength(50).HasDefaultValue("Ground Floor");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasIndex(e => new { e.HotelId, e.RoomNumber }).IsUnique();

            entity.HasOne(d => d.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(d => d.HotelId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 9. RoomAllocations
        modelBuilder.Entity<RoomAllocation>(entity =>
        {
            entity.ToTable("room_allocations");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.RoomId).HasColumnName("room_id").HasMaxLength(50);
            entity.Property(e => e.AllocatedGender).HasColumnName("allocated_gender").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            entity.HasIndex(e => new { e.PackageId, e.RoomId }).IsUnique();

            entity.HasOne(d => d.Package)
                .WithMany(p => p.RoomAllocations)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Room)
                .WithMany(r => r.Allocations)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 10. YatriBeds
        modelBuilder.Entity<YatriBed>(entity =>
        {
            entity.ToTable("yatri_beds");
            entity.HasKey(e => new { e.RoomAllocationId, e.BedIndex });
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.RoomAllocationId).HasColumnName("room_allocation_id").HasMaxLength(50);
            entity.Property(e => e.BedIndex).HasColumnName("bed_index");

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.Beds)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.RoomAllocation)
                .WithMany(ra => ra.Beds)
                .HasForeignKey(d => d.RoomAllocationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 11. Vehicles
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.ToTable("vehicles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(20);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.NumberPlate).HasColumnName("number_plate").HasMaxLength(50);
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.DriverName).HasColumnName("driver_name").HasMaxLength(255);
            entity.Property(e => e.DriverPhone).HasColumnName("driver_phone").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");
        });

        // 12. VehicleTrips
        modelBuilder.Entity<VehicleTrip>(entity =>
        {
            entity.ToTable("vehicle_trips");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.VehicleId).HasColumnName("vehicle_id").HasMaxLength(50);
            entity.Property(e => e.Route).HasColumnName("route");
            entity.Property(e => e.CurrentLocation).HasColumnName("current_location").HasMaxLength(255);
            entity.Property(e => e.EtaMinutes).HasColumnName("eta_minutes");
            entity.Property(e => e.TransitStatus).HasColumnName("transit_status").HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasIndex(e => new { e.PackageId, e.VehicleId }).IsUnique();

            entity.HasOne(d => d.Package)
                .WithMany(p => p.VehicleTrips)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Vehicle)
                .WithMany(v => v.Trips)
                .HasForeignKey(d => d.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 13. YatriSeats
        modelBuilder.Entity<YatriSeat>(entity =>
        {
            entity.ToTable("yatri_seats");
            entity.HasKey(e => new { e.VehicleTripId, e.SeatNumber });
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.VehicleTripId).HasColumnName("vehicle_trip_id").HasMaxLength(50);
            entity.Property(e => e.SeatNumber).HasColumnName("seat_number");

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.Seats)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.VehicleTrip)
                .WithMany(vt => vt.Seats)
                .HasForeignKey(d => d.VehicleTripId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 14. YatriGroups
        modelBuilder.Entity<YatriGroup>(entity =>
        {
            entity.ToTable("yatri_groups");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.GroupName).HasColumnName("group_name").HasMaxLength(200);
            entity.Property(e => e.GroupColor).HasColumnName("group_color").HasMaxLength(50).HasDefaultValue("");
            entity.Property(e => e.LeaderYatriId).HasColumnName("leader_yatri_id").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.YatriGroups)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 15. YatriPayments
        modelBuilder.Entity<YatriPayment>(entity =>
        {
            entity.ToTable("yatri_payments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").UseIdentityAlwaysColumn();
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(10, 2);
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Time).HasColumnName("time").HasMaxLength(20);
            entity.Property(e => e.Method).HasColumnName("method").HasMaxLength(50);
            entity.Property(e => e.Remarks).HasColumnName("remarks").HasDefaultValue("");

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.Payments)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 16. YatriAttendance
        modelBuilder.Entity<YatriAttendance>(entity =>
        {
            entity.ToTable("yatri_attendance");
            entity.HasKey(e => new { e.YatriId, e.CheckpointId });
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.CheckpointId).HasColumnName("checkpoint_id").HasMaxLength(100);
            entity.Property(e => e.IsPresent).HasColumnName("is_present").HasDefaultValue(true);
            entity.Property(e => e.MarkedAt).HasColumnName("marked_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.AttendanceCheckpoints)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 17. Expenses
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.ToTable("expenses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Department).HasColumnName("department").HasMaxLength(30);
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(10, 2);
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20);
            entity.Property(e => e.Vendor).HasColumnName("vendor").HasMaxLength(255);
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(50).HasDefaultValue("expense");
            entity.Property(e => e.DonationFrom).HasColumnName("donation_from").HasMaxLength(255).HasDefaultValue("");
            entity.Property(e => e.DonatedTo).HasColumnName("donated_to").HasMaxLength(255).HasDefaultValue("");
            entity.Property(e => e.ThroughWhom).HasColumnName("through_whom").HasMaxLength(50);
            entity.Property(e => e.VolunteerId).HasColumnName("volunteer_id").HasMaxLength(50);
            entity.Property(e => e.PayeeYatriId).HasColumnName("payee_yatri_id").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Expenses)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 18. Incomes
        modelBuilder.Entity<Income>(entity =>
        {
            entity.ToTable("incomes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(50);
            entity.Property(e => e.ReceivedFrom).HasColumnName("received_from").HasMaxLength(255);
            entity.Property(e => e.Amount).HasColumnName("amount").HasPrecision(10, 2);
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.Mode).HasColumnName("mode").HasMaxLength(50);
            entity.Property(e => e.Description).HasColumnName("description").HasDefaultValue("");
            entity.Property(e => e.LinkedYatriId).HasColumnName("linked_yatri_id").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Incomes)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 19. Announcements
        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.ToTable("announcements");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255);
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.Time).HasColumnName("time");
            entity.Property(e => e.Priority).HasColumnName("priority").HasMaxLength(10);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Announcements)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 20. MedicalIncidents
        modelBuilder.Entity<MedicalIncident>(entity =>
        {
            entity.ToTable("medical_incidents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.YatriName).HasColumnName("yatri_name").HasMaxLength(255);
            entity.Property(e => e.Symptoms).HasColumnName("symptoms");
            entity.Property(e => e.Treatment).HasColumnName("treatment");
            entity.Property(e => e.DoctorName).HasColumnName("doctor_name").HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(30);
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.MedicalIncidents)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Yatri)
                .WithMany()
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 21. Volunteers
        modelBuilder.Entity<Volunteer>(entity =>
        {
            entity.ToTable("volunteers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.PackageId).HasColumnName("package_id").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
            entity.Property(e => e.AssignedDepartment).HasColumnName("assigned_department").HasMaxLength(30);
            entity.Property(e => e.Shift).HasColumnName("shift").HasMaxLength(50);
            entity.Property(e => e.DutyLocation).HasColumnName("duty_location").HasMaxLength(255);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20);
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.AdvanceAmount).HasColumnName("advance_amount").HasPrecision(10, 2).HasDefaultValue(0m);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()");

            entity.HasOne(d => d.Package)
                .WithMany(p => p.Volunteers)
                .HasForeignKey(d => d.PackageId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Yatri)
                .WithMany(y => y.VolunteeredDepartments)
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // 22. LostAndFounds
        modelBuilder.Entity<LostAndFound>(entity =>
        {
            entity.ToTable("lost_and_found");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id").HasMaxLength(50);
            entity.Property(e => e.ItemName).HasColumnName("item_name").HasMaxLength(255);
            entity.Property(e => e.Description).HasColumnName("description").HasDefaultValue("");
            entity.Property(e => e.Category).HasColumnName("category").HasMaxLength(100).HasDefaultValue("");
            entity.Property(e => e.YatriId).HasColumnName("yatri_id").HasMaxLength(50);
            entity.Property(e => e.YatriName).HasColumnName("yatri_name").HasMaxLength(255).HasDefaultValue("");
            entity.Property(e => e.YatriPhone).HasColumnName("yatri_phone").HasMaxLength(50).HasDefaultValue("");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20);
            entity.Property(e => e.ReportedDate).HasColumnName("reported_date");
            entity.Property(e => e.Location).HasColumnName("location").HasMaxLength(255).HasDefaultValue("");
            entity.Property(e => e.ClaimedBy).HasColumnName("claimed_by").HasMaxLength(255).HasDefaultValue("");

            entity.HasOne(d => d.Yatri)
                .WithMany()
                .HasForeignKey(d => d.YatriId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
