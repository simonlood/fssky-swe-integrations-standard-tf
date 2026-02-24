using Microsoft.AspNetCore.Mvc.Filters;

namespace IFS.Service.Infrastructure.Attributes;


[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class DomainApiKeyAuthAttribute : Attribute, IFilterMetadata
{
}