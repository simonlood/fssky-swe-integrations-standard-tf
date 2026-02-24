using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.Resource.PostResourceDetails;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories;

public class ResourceRepository(IHttpClientFactory factory) : IResourceRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "PrepareWorkOrderHandling.svc/Reference_MaintResourcesLov5";
    private const string ResourceDetailsUri = "ResourceDetailsHandling.svc/ResourceSet";
    private const string ResuourceIndividual = "ResourceIndividualsHandling.svc";

    public async Task<Result<List<ResourceIndividualModel>>> GetResourceIndividual(string filter = "")
    {
        string requestUri = $"{ResuourceIndividual}/Reference_Resource{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<ResourceIndividualModel>>("GetResourceIndividual");
    }

    public async Task<Result<string>> SetActive(string odataetag, int resourceSeq)
    {
        string requestUri = $"{ResuourceIndividual}/ResourceSet(ResourceSeq={resourceSeq})/IfsApp.ResourceIndividualsHandling.Resource_SetActive";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Post, requestUri, "{}", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("SetActive");
    }

    public async Task<Result<List<ResourceModel>>> GetResource(string resourceId)
    {
        string filter = $"?$top=1&$filter=ResourceType eq IfsApp.PrepareWorkOrderHandling.ResourceTypes'PERSON' and ResourceId eq '{resourceId ?? ""}'";
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<ResourceModel>>("GetResource");
    }

    public async Task<Result<List<ResourceModel>>> GetResourceGroup(string resourceId, string parentId)
    {
        string defaultResourceParentId = "TEKNIKER";
        string filter =
            $"?$top=1&$filter=ResourceType eq IfsApp.PrepareWorkOrderHandling.ResourceTypes'PERSON' and ResourceId eq '{resourceId ?? ""}'";

        string requestUri = $"{ServiceUri}{filter} and ResourceParentId eq '{parentId ?? defaultResourceParentId}'";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<ResourceModel>>("GetResourceGroup");

    }
    public async Task<Result<List<ResourceDetailsModel>>> GetResourceDetails(string parentId)
    {
        string filter = $"?$filter=Objstate eq IfsApp.ResourceDetailsHandling.ResourceState'Active'";
        string requestUri = $"{ResourceDetailsUri}{filter} and tolower(ResourceId) eq tolower('{parentId}')&$top=1";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<ResourceDetailsModel>>("GetResourceDetails");
    }

    public async Task<Result<string>> GetResourceConnectionSeq(int resourceSeq)
    {
        string path = $"(ResourceSeq={resourceSeq})/ResourceConnectionEmployeeArray/IfsApp.ResourceDetailsHandling.ResourceConnectionEmployee.Default()";
        string requestUri = $"{ResourceDetailsUri}{path}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseAndGetFieldOrFailure("ResourceConnectionSeq", "GetResourceConnectionSeq");
    }

    public async Task<Result<List<ResourceDetailsModel>>> PostResourceDetails(PostResourceDetailsRequest resourceDetails)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(resourceDetails);
        string requestUri = $"{ResourceDetailsUri}(ResourceSeq={resourceDetails.ResourceSeq})/ResourcePersonArray";
        var response = await _client.PostAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleResponseDefaultOrFailure<List<ResourceDetailsModel>>("PostResourceDetails");
    }

    public async Task<Result<string>> PatchMaintPersonEmployee(string payload, string empNo, int resourceSeq)
    {
        var requestUri = $"ResourceDetailsHandling.svc/ResourceSet(ResourceSeq={resourceSeq})/MaintPersonEmployeeArray(EmpNo='{empNo}',Company='{10}',ResourceSeq={resourceSeq})";
        // $"/MaintPersonEmployeeArray2(EmpNo='{empNo}',Company='{10}',ResourceSeq={resourceSeq});";

        var response = await _client.PatchAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleStringResponseOrFailure("PatchMaintPersonEmployee");
    }

    public async Task<Result<string>> PatchMaintInfo(string payload, string empNo, int resourceSeq, string companyId)
    {
        var requestUri = $"{ResourceDetailsUri}(ResourceSeq={resourceSeq})/MaintPersonEmployeeArray(EmpNo='{empNo}',Company='{companyId}',ResourceSeq={resourceSeq})" +
            $"/MaintPersonEmployeeArray2(EmpNo='{empNo}',Company='{companyId}',ResourceSeq={resourceSeq})";

        var response = await _client.PatchAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleStringResponseOrFailure("PatchMaintInfo");
    }
    public async Task<Result<string>> PatchResourceConnectionCompanySite(string payload, int connectionSeq, int resourceSeq)
    {
        // HACK: {connectionSeq - 2} don't know why but needs to be like this for some reason
        var requestUri = $"{ResourceDetailsUri}(ResourceSeq={resourceSeq})/ResourceConnectionCompanySiteArray" +
            $"(ResourceSeq={resourceSeq},ResourceConnectionSeq={connectionSeq - 2})";

        var response = await _client.PatchAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleStringResponseOrFailure("PatchResourceConnectionCompanySite");
    }

    public async Task<Result<ResourcePersonModel>> PostResourcePerson(string payload, int resourceSeq)
    {
        string requestUri = $"{ResourceDetailsUri}(ResourceSeq={resourceSeq})/ResourcePersonArray";
        var response = await _client.PostAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleResponseDefaultOrFailure<ResourcePersonModel>("PostResourcePerson");
    }

    public async Task<Result<ResourceEmployeeModel>> PostResourceEmployeeArray(string payload, int resourceSeq)
    {
        string requestUri = $"{ResourceDetailsUri}(ResourceSeq={resourceSeq})/ResourceConnectionEmployeeArray";
        var response = await _client.PostAsync(requestUri, new StringContent(payload, Encoding.UTF8, "application/json"));
        return await response.HandleResponseDefaultOrFailure<ResourceEmployeeModel>("PostResourceEmployeeArray");
    }
}
