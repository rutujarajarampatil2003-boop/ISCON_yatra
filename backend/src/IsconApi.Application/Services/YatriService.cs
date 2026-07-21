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

public class YatriService : IYatriService
{
    private readonly IIsconDbContext _context;

    public YatriService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<YatriDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var yatris = await _context.Yatris
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return yatris.Select(MapToDto);
    }

    public async Task<YatriDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var yatri = await _context.Yatris
            .AsNoTracking()
            .FirstOrDefaultAsync(y => y.Id == id, cancellationToken);

        return yatri == null ? null : MapToDto(yatri);
    }

    public async Task<YatriDto> CreateAsync(YatriDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Yatris.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, YatriDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Yatris.FirstOrDefaultAsync(y => y.Id == id, cancellationToken);
        if (entity == null) return false;

        entity.PackageId = dto.PackageId;
        entity.Name = dto.Name;
        entity.Age = dto.Age;
        entity.Gender = dto.Gender;
        entity.Phone = dto.Phone;
        entity.BookingType = dto.BookingType;
        entity.IdType = dto.IdType;
        entity.IdNumber = dto.IdNumber;
        entity.Address = dto.Address;
        
        if (dto.EmergencyContact != null)
        {
            entity.EmergencyContact = new EmergencyContact
            {
                Name = dto.EmergencyContact.Name,
                Phone = dto.EmergencyContact.Phone,
                Relation = dto.EmergencyContact.Relation
            };
        }

        entity.PaymentStatus = dto.PaymentStatus;
        entity.AmountPaid = dto.AmountPaid;
        entity.TotalAmount = dto.TotalAmount;
        entity.BusAllocated = dto.BusAllocated;
        entity.RoomAllocated = dto.RoomAllocated;
        entity.CheckedIn = dto.CheckedIn;
        entity.CheckedOut = dto.CheckedOut;
        entity.Relationship = dto.Relationship;
        entity.RoomCostMode = dto.RoomCostMode;
        entity.RoomCharges = dto.RoomCharges;
        entity.GroupId = dto.GroupId;
        entity.IsGroupLeader = dto.IsGroupLeader;
        entity.InitiatedName = dto.InitiatedName;
        entity.MedicalConditions = dto.MedicalConditions ?? new List<string>();
        entity.BloodGroup = dto.BloodGroup;
        entity.RiskLevel = dto.RiskLevel;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Yatris.FirstOrDefaultAsync(y => y.Id == id, cancellationToken);
        if (entity == null) return false;

        _context.Yatris.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static YatriDto MapToDto(Yatri entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Name = entity.Name,
        Age = entity.Age,
        Gender = entity.Gender,
        Phone = entity.Phone,
        BookingType = entity.BookingType,
        IdType = entity.IdType,
        IdNumber = entity.IdNumber,
        Address = entity.Address,
        EmergencyContact = entity.EmergencyContact == null ? new EmergencyContactDto() : new EmergencyContactDto
        {
            Name = entity.EmergencyContact.Name,
            Phone = entity.EmergencyContact.Phone,
            Relation = entity.EmergencyContact.Relation
        },
        PaymentStatus = entity.PaymentStatus,
        AmountPaid = entity.AmountPaid,
        TotalAmount = entity.TotalAmount,
        BusAllocated = entity.BusAllocated,
        RoomAllocated = entity.RoomAllocated,
        CheckedIn = entity.CheckedIn,
        CheckedOut = entity.CheckedOut,
        Relationship = entity.Relationship,
        RoomCostMode = entity.RoomCostMode,
        RoomCharges = entity.RoomCharges,
        GroupId = entity.GroupId,
        IsGroupLeader = entity.IsGroupLeader,
        InitiatedName = entity.InitiatedName,
        MedicalConditions = entity.MedicalConditions ?? new List<string>(),
        BloodGroup = entity.BloodGroup,
        RiskLevel = entity.RiskLevel
    };

    private static Yatri MapToEntity(YatriDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        Name = dto.Name,
        Age = dto.Age,
        Gender = dto.Gender,
        Phone = dto.Phone,
        BookingType = dto.BookingType,
        IdType = dto.IdType,
        IdNumber = dto.IdNumber,
        Address = dto.Address,
        EmergencyContact = dto.EmergencyContact == null ? new EmergencyContact() : new EmergencyContact
        {
            Name = dto.EmergencyContact.Name,
            Phone = dto.EmergencyContact.Phone,
            Relation = dto.EmergencyContact.Relation
        },
        PaymentStatus = dto.PaymentStatus,
        AmountPaid = dto.AmountPaid,
        TotalAmount = dto.TotalAmount,
        BusAllocated = dto.BusAllocated,
        RoomAllocated = dto.RoomAllocated,
        CheckedIn = dto.CheckedIn,
        CheckedOut = dto.CheckedOut,
        Relationship = dto.Relationship,
        RoomCostMode = dto.RoomCostMode,
        RoomCharges = dto.RoomCharges,
        GroupId = dto.GroupId,
        IsGroupLeader = dto.IsGroupLeader,
        InitiatedName = dto.InitiatedName,
        MedicalConditions = dto.MedicalConditions ?? new List<string>(),
        BloodGroup = dto.BloodGroup,
        RiskLevel = dto.RiskLevel
    };
}
