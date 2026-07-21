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

public class PackageService : IPackageService
{
    private readonly IIsconDbContext _context;

    public PackageService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PackageDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var packages = await _context.Packages
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return packages.Select(MapToDto);
    }

    public async Task<PackageDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var package = await _context.Packages
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        return package == null ? null : MapToDto(package);
    }

    public async Task<PackageDto> CreateAsync(PackageDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Packages.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, PackageDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Packages.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (entity == null) return false;

        entity.Name = dto.Name;
        entity.StartDate = dto.StartDate;
        entity.EndDate = dto.EndDate;
        entity.CostPerPerson = dto.CostPerPerson;
        entity.Status = dto.Status;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Packages.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (entity == null) return false;

        _context.Packages.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static PackageDto MapToDto(Package entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        CostPerPerson = entity.CostPerPerson,
        Status = entity.Status
    };

    private static Package MapToEntity(PackageDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        Name = dto.Name,
        StartDate = dto.StartDate,
        EndDate = dto.EndDate,
        CostPerPerson = dto.CostPerPerson,
        Status = dto.Status
    };
}
