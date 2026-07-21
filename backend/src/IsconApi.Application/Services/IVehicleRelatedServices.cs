using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IVehicleService
{
    Task<IEnumerable<VehicleDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<VehicleDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<VehicleDto> CreateAsync(VehicleDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, VehicleDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IVehicleTripService
{
    Task<IEnumerable<VehicleTripDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<VehicleTripDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<VehicleTripDto> CreateAsync(VehicleTripDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, VehicleTripDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
