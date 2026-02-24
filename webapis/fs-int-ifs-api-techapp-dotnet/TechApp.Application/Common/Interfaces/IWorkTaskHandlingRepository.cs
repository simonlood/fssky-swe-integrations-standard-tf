using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Common.Interfaces
{
    public interface IWorkTaskHandlingRepository
    {
        Task<Result<JtTaskSalesLineModel>> PostJtTaskSalesLine(PostJtTaskSalesLineRequest request);
        Task<Result<List<JtTaskSalesLineModel>>> GetJtTaskSalesLine(string? filter);
        Task<Result<object?>> DeleteJtTaskSalesLine(int SalesLineSeq);
    }
}
