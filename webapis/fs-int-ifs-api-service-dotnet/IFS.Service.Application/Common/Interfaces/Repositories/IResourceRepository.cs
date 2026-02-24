using IFS.Service.Application.Resource.PostResourceDetails;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IResourceRepository
{
    Task<Result<List<ResourceIndividualModel>>> GetResourceIndividual(string filter = "");
    Task<Result<string>> SetActive(string odataetag, int resourceSeq);
    Task<Result<List<ResourceModel>>> GetResource(string resourceId);
    Task<Result<List<ResourceModel>>> GetResourceGroup(string resourceId, string parentId);
    Task<Result<List<ResourceDetailsModel>>> GetResourceDetails(string parentId);
    Task<Result<List<ResourceDetailsModel>>> PostResourceDetails(PostResourceDetailsRequest resourceDetails);
    Task<Result<string>> PatchMaintPersonEmployee(string payload, string empNo, int resourceSeq);
    Task<Result<string>> PatchMaintInfo(string payload, string empNo, int resourceSeq, string companyId);
    Task<Result<ResourcePersonModel>> PostResourcePerson(string payload, int resourceSeq);
    Task<Result<string>> GetResourceConnectionSeq(int resourceSeq);
    Task<Result<ResourceEmployeeModel>> PostResourceEmployeeArray(string payload, int resourceSeq);
    Task<Result<string>> PatchResourceConnectionCompanySite(string payload, int connectionSeq, int resourceSeq);
}
