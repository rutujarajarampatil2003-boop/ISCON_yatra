using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IAnnouncementService
{
    Task<IEnumerable<AnnouncementDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<AnnouncementDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<AnnouncementDto> CreateAsync(AnnouncementDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, AnnouncementDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IIncomeService
{
    Task<IEnumerable<IncomeDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IncomeDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IncomeDto> CreateAsync(IncomeDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, IncomeDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IMedicalIncidentService
{
    Task<IEnumerable<MedicalIncidentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<MedicalIncidentDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<MedicalIncidentDto> CreateAsync(MedicalIncidentDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, MedicalIncidentDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IVolunteerService
{
    Task<IEnumerable<VolunteerDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<VolunteerDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<VolunteerDto> CreateAsync(VolunteerDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, VolunteerDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface ILostAndFoundService
{
    Task<IEnumerable<LostAndFoundDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<LostAndFoundDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<LostAndFoundDto> CreateAsync(LostAndFoundDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, LostAndFoundDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
