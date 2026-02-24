using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;
using MediatR;

namespace IFS.Service.Application.EmployeeAddress;

public record GetQryPersAddressRequest(
    string? Filter,
    string? Select,
    string? Expand,
    string? Skip,
    string? Count) : IRequest<Result<List<QryPersAddressModel>>>;