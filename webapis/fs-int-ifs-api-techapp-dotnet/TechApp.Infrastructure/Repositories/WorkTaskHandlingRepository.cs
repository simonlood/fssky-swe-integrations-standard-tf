using TechApp.Application.Common.Interfaces;
using TechApp.Application.Common.Extensions;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;
using TechApp.Application.Requests.WorkTask;
using TechApp.Application.Common.Helpers;

namespace TechApp.Infrastructure.Repositories;

public class WorkTaskHandlingRepository : IWorkTaskHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string WorkTaskHandling = "WorkTaskHandling.svc";

    public WorkTaskHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<JtTaskSalesLineModel>> PostJtTaskSalesLine(PostJtTaskSalesLineRequest request)
    {
        var requestUri = $"{WorkTaskHandling}/JtTaskSalesLineSet";
        var payload = await JsonHelper.SerializeFromClassAsync(request);
        var response = await _httpClient.SendAsyncWithHeaders(HttpMethod.Post, requestUri, payload, []);

        return await response.HandleResponseDefaultOrFailure<JtTaskSalesLineModel>("PostJtTaskSalesLine");
    }

    public async Task<Result<List<JtTaskSalesLineModel>>> GetJtTaskSalesLine(string? filter)
    {
        var requestUri = $"{WorkTaskHandling}/JtTaskSalesLineSet{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<JtTaskSalesLineModel>>("GetJtTaskSalesLine");
    }

    public async Task<Result<JtTaskSalesLineModel>> GetJtTaskSalesLine(int salesLineSeq)
    {
        var requestUri = $"{WorkTaskHandling}/JtTaskSalesLineSet(SalesLineSeq={salesLineSeq})";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<JtTaskSalesLineModel>("GetJtTaskSalesLine");
    }

    public async Task<Result<object?>> DeleteJtTaskSalesLine(int salesLineSeq)
    {
        var jtTaskSalesLine = await GetJtTaskSalesLine(salesLineSeq);

        if (jtTaskSalesLine.IsFailure)
        {
            return Result<object?>.Failure(jtTaskSalesLine.Error);
        }

        var requestUri = $"{WorkTaskHandling}/JtTaskSalesLineSet(SalesLineSeq={salesLineSeq})";
        var response = await _httpClient.SendAsyncWithHeaders(HttpMethod.Delete, requestUri, string.Empty, new Dictionary<string, string>()
        {
            ["If-Match"] = jtTaskSalesLine.Value.OdataEtag ?? string.Empty
        });

        return await response.HandleNoContentOrFailure("DeleteJtTaskSalesLine");
    }
}
