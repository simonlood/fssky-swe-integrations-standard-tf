using Microsoft.AspNetCore.Mvc.Filters;

namespace TechApp.Infrastructure.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class DomainApiKeyAuthAttribute : Attribute, IFilterMetadata
{
}
