using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IHotelService
{
    Task<IEnumerable<HotelDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<HotelDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<HotelDto> CreateAsync(HotelDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, HotelDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IRoomAllocationService
{
    Task<IEnumerable<RoomAllocationDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoomAllocationDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<RoomAllocationDto> CreateAsync(RoomAllocationDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, RoomAllocationDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
