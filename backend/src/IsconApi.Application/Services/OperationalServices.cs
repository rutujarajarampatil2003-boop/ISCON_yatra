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

// 1. Announcement
public class AnnouncementService : IAnnouncementService
{
    private readonly IIsconDbContext _context;

    public AnnouncementService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AnnouncementDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Announcements.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<AnnouncementDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Announcements.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Announcement), id);
        return MapToDto(entity);
    }

    public async Task<AnnouncementDto> CreateAsync(AnnouncementDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;

        _context.Announcements.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, AnnouncementDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Announcements.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Announcement), id);

        entity.PackageId = dto.PackageId;
        entity.Title = dto.Title;
        entity.Content = dto.Content;
        entity.Time = dto.Time;
        entity.Priority = dto.Priority;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Announcements.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Announcement), id);

        _context.Announcements.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static AnnouncementDto MapToDto(Announcement entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Title = entity.Title,
        Content = entity.Content,
        Time = entity.Time,
        Priority = entity.Priority
    };

    private static Announcement MapToEntity(AnnouncementDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        Title = dto.Title,
        Content = dto.Content,
        Time = dto.Time,
        Priority = dto.Priority
    };
}

// 2. Income
public class IncomeService : IIncomeService
{
    private readonly IIsconDbContext _context;

    public IncomeService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<IncomeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Incomes.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<IncomeDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Incomes.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Income), id);
        return MapToDto(entity);
    }

    public async Task<IncomeDto> CreateAsync(IncomeDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Incomes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, IncomeDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Incomes.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Income), id);

        entity.PackageId = dto.PackageId;
        entity.Type = dto.Type;
        entity.ReceivedFrom = dto.ReceivedFrom;
        entity.Amount = dto.Amount;
        entity.Date = dto.Date;
        entity.Mode = dto.Mode;
        entity.Description = dto.Description;
        entity.LinkedYatriId = dto.LinkedYatriId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Incomes.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Income), id);

        _context.Incomes.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static IncomeDto MapToDto(Income entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Type = entity.Type,
        ReceivedFrom = entity.ReceivedFrom,
        Amount = entity.Amount,
        Date = entity.Date,
        Mode = entity.Mode,
        Description = entity.Description,
        LinkedYatriId = entity.LinkedYatriId
    };

    private static Income MapToEntity(IncomeDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        Type = dto.Type,
        ReceivedFrom = dto.ReceivedFrom,
        Amount = dto.Amount,
        Date = dto.Date,
        Mode = dto.Mode,
        Description = dto.Description,
        LinkedYatriId = dto.LinkedYatriId
    };
}

// 3. MedicalIncident
public class MedicalIncidentService : IMedicalIncidentService
{
    private readonly IIsconDbContext _context;

    public MedicalIncidentService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MedicalIncidentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.MedicalIncidents.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<MedicalIncidentDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.MedicalIncidents.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(MedicalIncident), id);
        return MapToDto(entity);
    }

    public async Task<MedicalIncidentDto> CreateAsync(MedicalIncidentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.MedicalIncidents.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, MedicalIncidentDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.MedicalIncidents.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(MedicalIncident), id);

        entity.PackageId = dto.PackageId;
        entity.YatriId = dto.YatriId;
        entity.YatriName = dto.YatriName;
        entity.Symptoms = dto.Symptoms;
        entity.Treatment = dto.Treatment;
        entity.DoctorName = dto.DoctorName;
        entity.Status = dto.Status;
        entity.Date = dto.Date;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.MedicalIncidents.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(MedicalIncident), id);

        _context.MedicalIncidents.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static MedicalIncidentDto MapToDto(MedicalIncident entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        YatriId = entity.YatriId,
        YatriName = entity.YatriName,
        Symptoms = entity.Symptoms,
        Treatment = entity.Treatment,
        DoctorName = entity.DoctorName,
        Status = entity.Status,
        Date = entity.Date
    };

    private static MedicalIncident MapToEntity(MedicalIncidentDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        YatriId = dto.YatriId,
        YatriName = dto.YatriName,
        Symptoms = dto.Symptoms,
        Treatment = dto.Treatment,
        DoctorName = dto.DoctorName,
        Status = dto.Status,
        Date = dto.Date
    };
}

// 4. Volunteer
public class VolunteerService : IVolunteerService
{
    private readonly IIsconDbContext _context;

    public VolunteerService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VolunteerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.Volunteers.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<VolunteerDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Volunteers.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Volunteer), id);
        return MapToDto(entity);
    }

    public async Task<VolunteerDto> CreateAsync(VolunteerDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        _context.Volunteers.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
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

    public async Task<bool> UpdateAsync(string id, VolunteerDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.Volunteers.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(Volunteer), id);

        entity.PackageId = dto.PackageId;
        entity.Name = dto.Name;
        entity.Phone = dto.Phone;
        entity.AssignedDepartment = NormalizeVolunteerDepartment(dto.AssignedDepartment);
        entity.Shift = dto.Shift;
        entity.DutyLocation = dto.DutyLocation;
        entity.Status = NormalizeVolunteerStatus(dto.Status);
        entity.YatriId = dto.YatriId;
        entity.AdvanceAmount = dto.AdvanceAmount;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var decodedId = System.Net.WebUtility.UrlDecode(id);

        // 1. Unlink any expenses referencing this volunteer ID or decoded ID
        var linkedExpenses = await _context.Expenses
            .Where(e => e.VolunteerId == id || e.VolunteerId == decodedId)
            .ToListAsync(cancellationToken);

        foreach (var exp in linkedExpenses)
        {
            exp.VolunteerId = null;
        }

        // 2. Find volunteer by ID
        var entity = await _context.Volunteers.FirstOrDefaultAsync(e => e.Id == id || e.Id == decodedId || e.Id.ToLower() == decodedId.ToLower(), cancellationToken);
        if (entity != null)
        {
            _context.Volunteers.Remove(entity);
        }

        await _context.SaveChangesAsync(cancellationToken);

        // 3. Additional raw SQL cleanup fallback
        try
        {
            await _context.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM volunteers WHERE id = {id} OR id = {decodedId}", cancellationToken);
        }
        catch
        {
            // Ignore if entity was already removed by SaveChangesAsync
        }

        return true;
    }

    private static VolunteerDto MapToDto(Volunteer entity) => new()
    {
        Id = entity.Id,
        PackageId = entity.PackageId,
        Name = entity.Name,
        Phone = entity.Phone,
        AssignedDepartment = entity.AssignedDepartment,
        Shift = entity.Shift,
        DutyLocation = entity.DutyLocation,
        Status = entity.Status,
        YatriId = entity.YatriId,
        AdvanceAmount = entity.AdvanceAmount
    };

    private static Volunteer MapToEntity(VolunteerDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        PackageId = dto.PackageId,
        Name = dto.Name,
        Phone = dto.Phone,
        AssignedDepartment = NormalizeVolunteerDepartment(dto.AssignedDepartment),
        Shift = dto.Shift,
        DutyLocation = dto.DutyLocation,
        Status = NormalizeVolunteerStatus(dto.Status),
        YatriId = dto.YatriId,
        AdvanceAmount = dto.AdvanceAmount
    };
}

// 5. LostAndFound
public class LostAndFoundService : ILostAndFoundService
{
    private readonly IIsconDbContext _context;

    public LostAndFoundService(IIsconDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LostAndFoundDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _context.LostAndFounds.AsNoTracking().ToListAsync(cancellationToken);
        return entities.Select(MapToDto);
    }

    public async Task<LostAndFoundDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.LostAndFounds.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(LostAndFound), id);
        return MapToDto(entity);
    }

    public async Task<LostAndFoundDto> CreateAsync(LostAndFoundDto dto, CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(dto);
        _context.LostAndFounds.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(string id, LostAndFoundDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await _context.LostAndFounds.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(LostAndFound), id);

        entity.ItemName = dto.ItemName;
        entity.Description = dto.Description;
        entity.Category = dto.Category;
        entity.YatriId = dto.YatriId;
        entity.YatriName = dto.YatriName;
        entity.YatriPhone = dto.YatriPhone;
        entity.Status = dto.Status;
        entity.ReportedDate = dto.ReportedDate;
        entity.Location = dto.Location;
        entity.ClaimedBy = dto.ClaimedBy;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.LostAndFounds.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (entity == null) throw new NotFoundException(nameof(LostAndFound), id);

        _context.LostAndFounds.Remove(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static LostAndFoundDto MapToDto(LostAndFound entity) => new()
    {
        Id = entity.Id,
        ItemName = entity.ItemName,
        Description = entity.Description,
        Category = entity.Category,
        YatriId = entity.YatriId,
        YatriName = entity.YatriName,
        YatriPhone = entity.YatriPhone,
        Status = entity.Status,
        ReportedDate = entity.ReportedDate,
        Location = entity.Location,
        ClaimedBy = entity.ClaimedBy
    };

    private static LostAndFound MapToEntity(LostAndFoundDto dto) => new()
    {
        Id = dto.Id ?? Guid.NewGuid().ToString(),
        ItemName = dto.ItemName,
        Description = dto.Description,
        Category = dto.Category,
        YatriId = dto.YatriId,
        YatriName = dto.YatriName,
        YatriPhone = dto.YatriPhone,
        Status = dto.Status,
        ReportedDate = dto.ReportedDate,
        Location = dto.Location,
        ClaimedBy = dto.ClaimedBy
    };
}
