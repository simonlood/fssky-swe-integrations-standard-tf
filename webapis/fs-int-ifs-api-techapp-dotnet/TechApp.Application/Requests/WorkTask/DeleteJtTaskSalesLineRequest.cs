using MediatR;
using TechApp.Domain.Abstractions;

namespace TechApp.Application.Requests.WorkTask;

public record DeleteJtTaskSalesLineRequest(int SalesLineSeq) : IRequest<Result<object?>>;
