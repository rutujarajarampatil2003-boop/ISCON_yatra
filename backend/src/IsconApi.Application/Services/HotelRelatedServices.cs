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

// 1. Hotel
public class HotelService : IHotelService
{
    private readonly IIsconDbContext _context;

    public HotelService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<HotelDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Hotels.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<HotelDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Hotels.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Hotel), id);
        return MapToDto(entity);
    }

    public async Task<HotelDto> CreateAsync(HotelDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Hotels.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, HotelDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Hotels.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Hotel), id);

        entity.Name = dto.Name;
        entity.ManagerName = dto.ManagerName;
        entity.Phone = dto.Phone;
        entity.Address = dto.Address;
        entity.Email = dto.Email;
        entity.City = dto.City;
        entity.Rating = dto.Rating;
        entity.GstNo = dto.GstNo;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Hotels.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Hotel), id);

        _context.Hotels.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static HotelDto MapToDto(Hotel entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        ManagerName = entity.ManagerName,
        Phone = entity.Phone,
        Address = entity.Address,
        Email = entity.Email,
        City = entity.City,
        Rating = entity.Rating,
        GstNo = entity.GstNo
    };

    private static Hotel MapToEntity(HotelDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        Name = dto.Name,
        ManagerName = dto.ManagerName,
        Phone = dto.Phone,
        Address = dto.Address,
        Email = dto.Email,
        City = dto.City,
        Rating = dto.Rating,
        GstNo = dto.GstNo
    };
}

// 2. RoomAllocation
public class RoomAllocationService : IRoomAllocationService
{
    private readonly IIsconDbContext _context;

    public RoomAllocationService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RoomAllocationDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.RoomAllocations.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<RoomAllocationDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.RoomAllocations.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(RoomAllocation), id);
        return MapToDto(entity);
    }

    public async Task<RoomAllocationDto> CreateAsync(RoomAllocationDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;

        _context.RoomAllocations.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, RoomAllocationDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.RoomAllocations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(RoomAllocation), id);

        entity.PackageId = dto.PackageId;
        entity.RoomId = dto.RoomId;
        entity.AllocatedGender = dto.AllocatedGender;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.RoomAllocations.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(RoomAllocation), id);

        _context.RoomAllocations.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static RoomAllocationDto MapToDto(RoomAllocation entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        RoomId = entity.RoomId,
        AllocatedGender = entity.AllocatedGender
    };

    private static RoomAllocation MapToEntity(RoomAllocationDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        RoomId = dto.RoomId,
        AllocatedGender = dto.AllocatedGender
    };
}
