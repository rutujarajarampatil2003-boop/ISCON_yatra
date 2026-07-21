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

// 1. FamilyMember
public class FamilyMemberService : IFamilyMemberService
{
    private readonly IIsconDbContext _context;

    public FamilyMemberService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<FamilyMemberDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.FamilyMembers.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<FamilyMemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FamilyMembers.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(FamilyMember), id);
        return MapToDto(entity);
    }

    public async Task<FamilyMemberDto> CreateAsync(FamilyMemberDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.FamilyMembers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, FamilyMemberDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FamilyMembers.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(FamilyMember), id);

        entity.Name = dto.Name;
        entity.Age = dto.Age;
        entity.Gender = dto.Gender;
        entity.Relationship = dto.Relationship;
        entity.AmountPaid = dto.AmountPaid;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.FamilyMembers.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(FamilyMember), id);

        _context.FamilyMembers.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static FamilyMemberDto MapToDto(FamilyMember entity) => new()
    {
        Id = entity.Id,
        YatriId = entity.YatriId,
        Name = entity.Name,
        Age = entity.Age,
        Gender = entity.Gender,
        Relationship = entity.Relationship,
        AmountPaid = entity.AmountPaid
    };

    private static FamilyMember MapToEntity(FamilyMemberDto dto) => new()
    {
        Id = dto.Id,
        YatriId = dto.YatriId,
        Name = dto.Name,
        Age = dto.Age,
        Gender = dto.Gender,
        Relationship = dto.Relationship,
        AmountPaid = dto.AmountPaid
    };
}

// 2. YatriGroup
public class YatriGroupService : IYatriGroupService
{
    private readonly IIsconDbContext _context;

    public YatriGroupService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriGroupDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.YatriGroups.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<YatriGroupDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriGroups.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriGroup), id);
        return MapToDto(entity);
    }

    public async Task<YatriGroupDto> CreateAsync(YatriGroupDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        _context.YatriGroups.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<bool> UpdateAsync(string id, YatriGroupDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriGroups.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriGroup), id);

        entity.GroupName = dto.GroupName;
        entity.GroupColor = dto.GroupColor;
        entity.LeaderYatriId = dto.LeaderYatriId;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriGroups.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriGroup), id);

        _context.YatriGroups.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriGroupDto MapToDto(YatriGroup entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        GroupName = entity.GroupName,
        GroupColor = entity.GroupColor,
        LeaderYatriId = entity.LeaderYatriId
    };

    private static YatriGroup MapToEntity(YatriGroupDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        GroupName = dto.GroupName,
        GroupColor = dto.GroupColor,
        LeaderYatriId = dto.LeaderYatriId
    };
}

// 3. YatriPayment
public class YatriPaymentService : IYatriPaymentService
{
    private readonly IIsconDbContext _context;

    public YatriPaymentService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriPaymentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.YatriPayments.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<YatriPaymentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriPayments.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriPayment), id);
        return MapToDto(entity);
    }

    public async Task<YatriPaymentDto> CreateAsync(YatriPaymentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.YatriPayments.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        dto.Id = entity.Id;
        return dto;
    }

    public async Task<bool> UpdateAsync(int id, YatriPaymentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriPayments.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriPayment), id);

        entity.Amount = dto.Amount;
        entity.Date = dto.Date;
        entity.Time = dto.Time;
        entity.Method = dto.Method;
        entity.Remarks = dto.Remarks;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriPayments.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriPayment), id);

        _context.YatriPayments.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriPaymentDto MapToDto(YatriPayment entity) => new()
    {
        Id = entity.Id,
        YatriId = entity.YatriId,
        Amount = entity.Amount,
        Date = entity.Date,
        Time = entity.Time,
        Method = entity.Method,
        Remarks = entity.Remarks
    };

    private static YatriPayment MapToEntity(YatriPaymentDto dto) => new()
    {
        Id = dto.Id,
        YatriId = dto.YatriId,
        Amount = dto.Amount,
        Date = dto.Date,
        Time = dto.Time,
        Method = dto.Method,
        Remarks = dto.Remarks
    };
}

// 4. YatriAttendance
public class YatriAttendanceService : IYatriAttendanceService
{
    private readonly IIsconDbContext _context;

    public YatriAttendanceService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriAttendanceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.YatriAttendances.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<YatriAttendanceDto?> GetByIdsAsync(string yatriId, string checkpointId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriAttendances.AsNoTracking()
            .FirstOrDefaultAsync(e => e.YatriId == yatriId && e.CheckpointId == checkpointId, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriAttendance), $"{yatriId}/{checkpointId}");
        return MapToDto(entity);
    }

    public async Task<YatriAttendanceDto> CreateAsync(YatriAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.MarkedAt = DateTimeOffset.UtcNow;
        _context.YatriAttendances.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<bool> UpdateAsync(string yatriId, string checkpointId, YatriAttendanceDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriAttendances
            .FirstOrDefaultAsync(e => e.YatriId == yatriId && e.CheckpointId == checkpointId, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriAttendance), $"{yatriId}/{checkpointId}");

        entity.IsPresent = dto.IsPresent;
        entity.MarkedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string yatriId, string checkpointId, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriAttendances
            .FirstOrDefaultAsync(e => e.YatriId == yatriId && e.CheckpointId == checkpointId, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriAttendance), $"{yatriId}/{checkpointId}");

        _context.YatriAttendances.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriAttendanceDto MapToDto(YatriAttendance entity) => new()
    {
        YatriId = entity.YatriId,
        CheckpointId = entity.CheckpointId,
        IsPresent = entity.IsPresent,
        MarkedAt = entity.MarkedAt
    };

    private static YatriAttendance MapToEntity(YatriAttendanceDto dto) => new()
    {
        YatriId = dto.YatriId,
        CheckpointId = dto.CheckpointId,
        IsPresent = dto.IsPresent,
        MarkedAt = dto.MarkedAt
    };
}

// 5. YatriSeat
public class YatriSeatService : IYatriSeatService
{
    private readonly IIsconDbContext _context;

    public YatriSeatService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriSeatDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.YatriSeats.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<YatriSeatDto?> GetByIdsAsync(string vehicleTripId, int seatNumber, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriSeats.AsNoTracking()
            .FirstOrDefaultAsync(e => e.VehicleTripId == vehicleTripId && e.SeatNumber == seatNumber, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriSeat), $"{vehicleTripId}/{seatNumber}");
        return MapToDto(entity);
    }

    public async Task<YatriSeatDto> CreateAsync(YatriSeatDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.YatriSeats.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<bool> DeleteAsync(string vehicleTripId, int seatNumber, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriSeats
            .FirstOrDefaultAsync(e => e.VehicleTripId == vehicleTripId && e.SeatNumber == seatNumber, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriSeat), $"{vehicleTripId}/{seatNumber}");

        _context.YatriSeats.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriSeatDto MapToDto(YatriSeat entity) => new()
    {
        YatriId = entity.YatriId,
        VehicleTripId = entity.VehicleTripId,
        SeatNumber = entity.SeatNumber
    };

    private static YatriSeat MapToEntity(YatriSeatDto dto) => new()
    {
        YatriId = dto.YatriId,
        VehicleTripId = dto.VehicleTripId,
        SeatNumber = dto.SeatNumber
    };
}

// 6. YatriBed
public class YatriBedService : IYatriBedService
{
    private readonly IIsconDbContext _context;

    public YatriBedService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriBedDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.YatriBeds.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<YatriBedDto?> GetByIdsAsync(string roomAllocationId, int bedIndex, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriBeds.AsNoTracking()
            .FirstOrDefaultAsync(e => e.RoomAllocationId == roomAllocationId && e.BedIndex == bedIndex, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriBed), $"{roomAllocationId}/{bedIndex}");
        return MapToDto(entity);
    }

    public async Task<YatriBedDto> CreateAsync(YatriBedDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.YatriBeds.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return dto;
    }

    public async Task<bool> DeleteAsync(string roomAllocationId, int bedIndex, CancellationToken cancellationToken = default)
    {
        var entity = await _context.YatriBeds
            .FirstOrDefaultAsync(e => e.RoomAllocationId == roomAllocationId && e.BedIndex == bedIndex, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(YatriBed), $"{roomAllocationId}/{bedIndex}");

        _context.YatriBeds.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriBedDto MapToDto(YatriBed entity) => new()
    {
        YatriId = entity.YatriId,
        RoomAllocationId = entity.RoomAllocationId,
        BedIndex = entity.BedIndex
    };

    private static YatriBed MapToEntity(YatriBedDto dto) => new()
    {
        YatriId = dto.YatriId,
        RoomAllocationId = dto.RoomAllocationId,
        BedIndex = dto.BedIndex
    };
}
