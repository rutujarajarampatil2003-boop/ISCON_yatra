using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IYatriService
{
    Task<IEnumerable<YatriDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<YatriDto> CreateAsync(YatriDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, YatriDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
