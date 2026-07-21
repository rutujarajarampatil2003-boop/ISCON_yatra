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

// 1. PackageDestination
public class PackageDestinationService : IPackageDestinationService
{
    private readonly IIsconDbContext _context;

    public PackageDestinationService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PackageDestinationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.PackageDestinations.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<PackageDestinationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageDestinations.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageDestination), id);
        return MapToDto(entity);
    }

    public async Task<PackageDestinationDto> CreateAsync(PackageDestinationDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.PackageDestinations.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, PackageDestinationDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageDestinations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageDestination), id);

        entity.PackageId = dto.PackageId;
        entity.Destination = dto.Destination;
        entity.SeqOrder = dto.SeqOrder;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageDestinations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageDestination), id);

        _context.PackageDestinations.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static PackageDestinationDto MapToDto(PackageDestination entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Destination = entity.Destination,
        SeqOrder = entity.SeqOrder
    };

    private static PackageDestination MapToEntity(PackageDestinationDto dto) => new()
    {
        Id = dto.Id,
        PackageId = dto.PackageId,
        Destination = dto.Destination,
        SeqOrder = dto.SeqOrder
    };
}

// 2. PackageItinerary
public class PackageItineraryService : IPackageItineraryService
{
    private readonly IIsconDbContext _context;

    public PackageItineraryService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PackageItineraryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.PackageItineraries.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<PackageItineraryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageItineraries.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageItinerary), id);
        return MapToDto(entity);
    }

    public async Task<PackageItineraryDto> CreateAsync(PackageItineraryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.PackageItineraries.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, PackageItineraryDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageItineraries.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageItinerary), id);

        entity.PackageId = dto.PackageId;
        entity.Day = dto.Day;
        entity.Destination = dto.Destination;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.PackageItineraries.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(PackageItinerary), id);

        _context.PackageItineraries.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static PackageItineraryDto MapToDto(PackageItinerary entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Day = entity.Day,
        Destination = entity.Destination
    };

    private static PackageItinerary MapToEntity(PackageItineraryDto dto) => new()
    {
        Id = dto.Id,
        PackageId = dto.PackageId,
        Day = dto.Day,
        Destination = dto.Destination
    };
}

// 3. ItinerarySchedule
public class ItineraryScheduleService : IItineraryScheduleService
{
    private readonly IIsconDbContext _context;

    public ItineraryScheduleService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ItineraryScheduleDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.ItinerarySchedules.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<ItineraryScheduleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ItinerarySchedules.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(ItinerarySchedule), id);
        return MapToDto(entity);
    }

    public async Task<ItineraryScheduleDto> CreateAsync(ItineraryScheduleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.ItinerarySchedules.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, ItineraryScheduleDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ItinerarySchedules.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(ItinerarySchedule), id);

        entity.ItineraryId = dto.ItineraryId;
        entity.TimeSlot = dto.TimeSlot;
        entity.Activity = dto.Activity;
        entity.Type = dto.Type;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ItinerarySchedules.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(ItinerarySchedule), id);

        _context.ItinerarySchedules.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ItineraryScheduleDto MapToDto(ItinerarySchedule entity) => new()
    {
        Id = entity.Id,
        ItineraryId = entity.ItineraryId,
        TimeSlot = entity.TimeSlot,
        Activity = entity.Activity,
        Type = entity.Type
    };

    private static ItinerarySchedule MapToEntity(ItineraryScheduleDto dto) => new()
    {
        Id = dto.Id,
        ItineraryId = dto.ItineraryId,
        TimeSlot = dto.TimeSlot,
        Activity = dto.Activity,
        Type = dto.Type
    };
}
