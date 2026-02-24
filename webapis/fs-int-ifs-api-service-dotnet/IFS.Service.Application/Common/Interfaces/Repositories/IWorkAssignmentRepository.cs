using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IWorkAssignmentRepository
{
    public Task<Result<List<WorkAssignmentModel>>> GetWorkAssignments(string filter = "");
    public Task<Result<string>> PostWorkAssignment(int woNo, int resourceSeq);
    public Task<Result<string>> ChangeWorkAssignmentStatus(int taskSeq, int executionInstanceSeq,
     string WorkTaskObjstate, string odataetag);
    public Task<Result<string>> ChangeWorkAssignmentStatusByKey(int taskSeq, int executionInstanceSeq,
     string WorkAssignmentObjstate, string odataetag);
}
