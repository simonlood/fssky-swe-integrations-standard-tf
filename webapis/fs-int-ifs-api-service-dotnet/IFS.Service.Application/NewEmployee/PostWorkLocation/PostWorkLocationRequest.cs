using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostWorkLocation;

public record PostWorkLocationRequest(
    string EmpNo,
    string CompanyId,
    string WorkLocationValidFrom,
    string WorkLocationValidTo,
    string AddressId,
    string ZipCode,
    string CompanyOffice,
    string Address1,
    string City,
    string Country,
    string ParentObjkey) : IRequest<Result<WorkLocationModel>>;
