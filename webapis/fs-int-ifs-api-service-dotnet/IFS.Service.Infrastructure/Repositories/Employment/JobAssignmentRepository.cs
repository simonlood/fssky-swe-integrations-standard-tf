using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Employment;

public class JobAssignmentRepository(IHttpClientFactory factory) : IJobAssignmentRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string AssignmentUri = "JobAssignmentHandling.svc";
    public async Task<Result<JobDetailsJobId>> GetJobDetailsJobId(CompanyId companyId, JobId jobId)
    {
        string requestUri = $"{AssignmentUri}/Reference_LovJob(CompanyId='{companyId.Value}',JobId='{jobId.Value}')";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<JobDetailsJobId>("GetJobDetailsJobId");
    }
}
