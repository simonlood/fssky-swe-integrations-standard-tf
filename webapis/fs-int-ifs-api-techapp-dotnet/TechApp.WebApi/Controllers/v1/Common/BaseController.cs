using Microsoft.AspNetCore.Mvc;
using TechApp.Infrastructure.Attributes;

namespace TechApp.WebApi.Controllers.v1.Common;

[ApiController]
[DomainApiKeyAuth]
[Consumes("application/json")]
[Produces("application/json")]
[Route("[controller]")]
public class BaseController
{
}
