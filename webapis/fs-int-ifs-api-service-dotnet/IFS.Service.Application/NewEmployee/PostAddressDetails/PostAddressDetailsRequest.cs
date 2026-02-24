using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostAddressDetails;

public record PostAddressDetailsRequest(
    string Objkey,
    string NewEmploymentObjkey) : IRequest<Result<string>>;
