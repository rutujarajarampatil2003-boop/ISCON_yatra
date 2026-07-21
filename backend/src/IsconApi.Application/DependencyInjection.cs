using Microsoft.Extensions.DependencyInjection;
using IsconApi.Application.Services;

namespace IsconApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IYatriService, YatriService>();
        services.AddScoped<IPackageService, PackageService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IRoomService, RoomService>();

        // Yatri-related services
        services.AddScoped<IFamilyMemberService, FamilyMemberService>();
        services.AddScoped<IYatriGroupService, YatriGroupService>();
        services.AddScoped<IYatriPaymentService, YatriPaymentService>();
        services.AddScoped<IYatriAttendanceService, YatriAttendanceService>();
        services.AddScoped<IYatriSeatService, YatriSeatService>();
        services.AddScoped<IYatriBedService, YatriBedService>();

        // Package-related services
        services.AddScoped<IPackageDestinationService, PackageDestinationService>();
        services.AddScoped<IPackageItineraryService, PackageItineraryService>();
        services.AddScoped<IItineraryScheduleService, ItineraryScheduleService>();

        // Hotel-related services
        services.AddScoped<IHotelService, HotelService>();
        services.AddScoped<IRoomAllocationService, RoomAllocationService>();

        // Vehicle-related services
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<IVehicleTripService, VehicleTripService>();

        // Operational services
        services.AddScoped<IAnnouncementService, AnnouncementService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<IMedicalIncidentService, MedicalIncidentService>();
        services.AddScoped<IVolunteerService, VolunteerService>();
        services.AddScoped<ILostAndFoundService, LostAndFoundService>();

        return services;
    }
}
