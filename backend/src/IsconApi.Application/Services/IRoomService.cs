using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IRoomService
{
    Task<IEnumerable<RoomDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<RoomDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<RoomDto> CreateAsync(RoomDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, RoomDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
