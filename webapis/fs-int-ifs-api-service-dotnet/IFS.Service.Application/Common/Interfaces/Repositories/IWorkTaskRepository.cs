using IFS.Service.Application.WorkTask.PatchWorkTask;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IWorkTaskRepository
{
    Task<Result<WorkTaskModel>> GetWorkTask(int taskSeq, string filter = "");
    Task<Result<List<WorkTaskModel>>> GetWorkTasks(string filter);
    Task<Result<WorkTaskModel>> PatchWorkTask(PatchWorkTaskRequest workTask);
    Task<Result<string>> DeleteWorkTask(int taskSeq, string odataetag);
    Task<Result<string>> ChangeStatus(int taskSeq, string objstate, string odataetag);
    Task<Result<string>> PatchSupplierInvoice(bool supplierInvioceStatus, int taskSeq);
    Task<Result<List<JtTaskCostLineModel>>> GetWorkTaskCostLines(string filter);
    Task<Result<List<JtTaskSalesLinesModel>>> GetWorkTaskSalesLines(string filter);
}
