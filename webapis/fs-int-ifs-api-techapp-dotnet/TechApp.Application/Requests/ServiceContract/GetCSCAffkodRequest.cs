using MediatR;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Requests.ServiceContract;

public record GetCSCAffkodRequest(string? Filter) : IRequest<Result<List<CSCAffkodModel>>>;
