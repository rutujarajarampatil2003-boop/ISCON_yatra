using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using IsconApi.Application.Common.Interfaces;
using IsconApi.Application.DTOs;
using IsconApi.Domain.Entities;

namespace IsconApi.Application.Services;

public class RoomService : IRoomService
{
    private readonly IIsconDbContext _context;

    public RoomService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var rooms = await _context.Rooms
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return rooms.Select(MapToDto);
    }

    public async Task<RoomDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var room = await _context.Rooms
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return room == null ? null : MapToDto(room);
    }

    public async Task<RoomDto> CreateAsync(RoomDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Rooms.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, RoomDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (entity == null) return false;

        entity.HotelId = dto.HotelId;
        entity.RoomNumber = dto.RoomNumber;
        entity.Type = dto.Type;
        entity.Capacity = dto.Capacity;
        entity.BuildingName = dto.BuildingName;
        entity.Floor = dto.Floor;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Rooms.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (entity == null) return false;

        _context.Rooms.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static RoomDto MapToDto(Room entity) => new()
    {
        Id = entity.Id,
        HotelId = entity.HotelId,
        RoomNumber = entity.RoomNumber,
        Type = entity.Type,
        Capacity = entity.Capacity,
        BuildingName = entity.BuildingName,
        Floor = entity.Floor
    };

    private static Room MapToEntity(RoomDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        HotelId = dto.HotelId,
        RoomNumber = dto.RoomNumber,
        Type = dto.Type,
        Capacity = dto.Capacity,
        BuildingName = dto.BuildingName,
        Floor = dto.Floor
    };
}
