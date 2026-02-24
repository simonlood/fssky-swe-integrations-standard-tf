using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostAddressDetails;

public sealed class PostAddressDetailsHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostAddressDetailsRequest, Result<string>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<string>> Handle(
        PostAddressDetailsRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var addressDetails = await _newEmploymentRepository.PostAddressDetails(payload);

        // return error
        if (addressDetails.IsFailure)
        {
            return Result<string>.Failure(addressDetails.Error);
        }

        return Result<string>.Success(addressDetails.Value);
    }
}
