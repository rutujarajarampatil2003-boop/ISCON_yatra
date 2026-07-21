using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IPackageService
{
    Task<IEnumerable<PackageDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PackageDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<PackageDto> CreateAsync(PackageDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, PackageDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
