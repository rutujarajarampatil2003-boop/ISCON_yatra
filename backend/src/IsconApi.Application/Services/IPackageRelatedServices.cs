using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IPackageDestinationService
{
    Task<IEnumerable<PackageDestinationDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PackageDestinationDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PackageDestinationDto> CreateAsync(PackageDestinationDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, PackageDestinationDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IPackageItineraryService
{
    Task<IEnumerable<PackageItineraryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PackageItineraryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PackageItineraryDto> CreateAsync(PackageItineraryDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, PackageItineraryDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IItineraryScheduleService
{
    Task<IEnumerable<ItineraryScheduleDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ItineraryScheduleDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ItineraryScheduleDto> CreateAsync(ItineraryScheduleDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, ItineraryScheduleDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
