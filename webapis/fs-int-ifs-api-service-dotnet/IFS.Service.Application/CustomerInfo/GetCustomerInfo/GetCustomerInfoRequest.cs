using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using MediatR;

namespace IFS.Service.Application.CustomerInfo.GetCustomerInfo;

public record GetCustomerInfoRequest(
    int Type,
    string? MchCode,
    string? Contract,
    string? CustomerNo) : IRequest<Result<List<CustomerInfoModel>>>;
