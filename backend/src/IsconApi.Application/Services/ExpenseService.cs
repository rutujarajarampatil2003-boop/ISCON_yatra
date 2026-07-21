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

public class ExpenseService : IExpenseService
{
    private readonly IIsconDbContext _context;

    public ExpenseService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ExpenseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var expenses = await _context.Expenses
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var expense = await _context.Expenses
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        return expense == null ? null : MapToDto(expense);
    }

    public async Task<ExpenseDto> CreateAsync(ExpenseDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Expenses.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, ExpenseDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) return false;

        entity.PackageId = dto.PackageId;
        entity.Department = dto.Department;
        entity.Description = dto.Description;
        entity.Amount = dto.Amount;
        entity.Date = dto.Date;
        entity.Status = dto.Status;
        entity.Vendor = dto.Vendor;
        entity.Type = dto.Type;
        entity.DonationFrom = dto.DonationFrom;
        entity.DonatedTo = dto.DonatedTo;
        entity.ThroughWhom = dto.ThroughWhom;
        entity.VolunteerId = dto.VolunteerId;
        entity.PayeeYatriId = dto.PayeeYatriId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) return false;

        _context.Expenses.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ExpenseDto MapToDto(Expense entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Department = entity.Department,
        Description = entity.Description,
        Amount = entity.Amount,
        Date = entity.Date,
        Status = entity.Status,
        Vendor = entity.Vendor,
        Type = entity.Type,
        DonationFrom = entity.DonationFrom,
        DonatedTo = entity.DonatedTo,
        ThroughWhom = entity.ThroughWhom,
        VolunteerId = entity.VolunteerId,
        PayeeYatriId = entity.PayeeYatriId
    };

    private static Expense MapToEntity(ExpenseDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        Department = dto.Department,
        Description = dto.Description,
        Amount = dto.Amount,
        Date = dto.Date,
        Status = dto.Status,
        Vendor = dto.Vendor,
        Type = dto.Type,
        DonationFrom = dto.DonationFrom,
        DonatedTo = dto.DonatedTo,
        ThroughWhom = dto.ThroughWhom,
        VolunteerId = dto.VolunteerId,
        PayeeYatriId = dto.PayeeYatriId
    };
}
