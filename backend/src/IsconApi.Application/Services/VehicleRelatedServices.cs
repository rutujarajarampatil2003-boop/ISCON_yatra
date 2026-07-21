using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IsconApi.Application.Common.Interfaces;
using IsconApi.Application.DTOs;
using IsconApi.Domain.Entities;
using IsconApi.Domain.Exceptions;

namespace IsconApi.Application.Services;

// 1. Vehicle
public class VehicleService : IVehicleService
{
    private readonly IIsconDbContext _context;

    public VehicleService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VehicleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Vehicles.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<VehicleDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Vehicles.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Vehicle), id);
        return MapToDto(entity);
    }

    public async Task<VehicleDto> CreateAsync(VehicleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Vehicles.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, VehicleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Vehicles.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Vehicle), id);

        entity.Type = dto.Type;
        entity.Name = dto.Name;
        entity.NumberPlate = dto.NumberPlate;
        entity.Capacity = dto.Capacity;
        entity.DriverName = dto.DriverName;
        entity.DriverPhone = dto.DriverPhone;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Vehicles.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Vehicle), id);

        _context.Vehicles.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static VehicleDto MapToDto(Vehicle entity) => new()
    {
        Id = entity.Id,
        Type = entity.Type,
        Name = entity.Name,
        NumberPlate = entity.NumberPlate,
        Capacity = entity.Capacity,
        DriverName = entity.DriverName,
        DriverPhone = entity.DriverPhone
    };

    private static Vehicle MapToEntity(VehicleDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        Type = dto.Type,
        Name = dto.Name,
        NumberPlate = dto.NumberPlate,
        Capacity = dto.Capacity,
        DriverName = dto.DriverName,
        DriverPhone = dto.DriverPhone
    };
}

// 2. VehicleTrip
public class VehicleTripService : IVehicleTripService
{
    private readonly IIsconDbContext _context;

    public VehicleTripService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VehicleTripDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.VehicleTrips.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<VehicleTripDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.VehicleTrips.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(VehicleTrip), id);
        return MapToDto(entity);
    }

    public async Task<VehicleTripDto> CreateAsync(VehicleTripDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.VehicleTrips.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, VehicleTripDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.VehicleTrips.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(VehicleTrip), id);

        entity.PackageId = dto.PackageId;
        entity.VehicleId = dto.VehicleId;
        entity.Route = dto.Route;
        entity.CurrentLocation = dto.CurrentLocation;
        entity.EtaMinutes = dto.EtaMinutes;
        entity.TransitStatus = dto.TransitStatus;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.VehicleTrips.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(VehicleTrip), id);

        _context.VehicleTrips.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static VehicleTripDto MapToDto(VehicleTrip entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        VehicleId = entity.VehicleId,
        Route = entity.Route,
        CurrentLocation = entity.CurrentLocation,
        EtaMinutes = entity.EtaMinutes,
        TransitStatus = entity.TransitStatus
    };

    private static VehicleTrip MapToEntity(VehicleTripDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        VehicleId = dto.VehicleId,
        Route = dto.Route,
        CurrentLocation = dto.CurrentLocation,
        EtaMinutes = dto.EtaMinutes,
        TransitStatus = dto.TransitStatus
    };
}
