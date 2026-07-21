using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IsconApi.Application.DTOs;

namespace IsconApi.Application.Services;

public interface IFamilyMemberService
{
    Task<IEnumerable<FamilyMemberDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FamilyMemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<FamilyMemberDto> CreateAsync(FamilyMemberDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, FamilyMemberDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IYatriGroupService
{
    Task<IEnumerable<YatriGroupDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriGroupDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<YatriGroupDto> CreateAsync(YatriGroupDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string id, YatriGroupDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}

public interface IYatriPaymentService
{
    Task<IEnumerable<YatriPaymentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriPaymentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<YatriPaymentDto> CreateAsync(YatriPaymentDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, YatriPaymentDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IYatriAttendanceService
{
    Task<IEnumerable<YatriAttendanceDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriAttendanceDto?> GetByIdsAsync(string yatriId, string checkpointId, CancellationToken cancellationToken = default);
    Task<YatriAttendanceDto> CreateAsync(YatriAttendanceDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(string yatriId, string checkpointId, YatriAttendanceDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string yatriId, string checkpointId, CancellationToken cancellationToken = default);
}

public interface IYatriSeatService
{
    Task<IEnumerable<YatriSeatDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriSeatDto?> GetByIdsAsync(string vehicleTripId, int seatNumber, CancellationToken cancellationToken = default);
    Task<YatriSeatDto> CreateAsync(YatriSeatDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string vehicleTripId, int seatNumber, CancellationToken cancellationToken = default);
}

public interface IYatriBedService
{
    Task<IEnumerable<YatriBedDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<YatriBedDto?> GetByIdsAsync(string roomAllocationId, int bedIndex, CancellationToken cancellationToken = default);
    Task<YatriBedDto> CreateAsync(YatriBedDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(string roomAllocationId, int bedIndex, CancellationToken cancellationToken = default);
}
