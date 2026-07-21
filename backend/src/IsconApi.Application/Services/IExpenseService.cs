using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ExpenseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<ExpenseDto> CreateAsync(ExpenseDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, ExpenseDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}
