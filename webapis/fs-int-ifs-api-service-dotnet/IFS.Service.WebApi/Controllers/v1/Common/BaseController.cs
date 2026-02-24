using IFS.Service.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace IFS.Service.WebApi.Controllers.v1.Common;


[ApiController]
[DomainApiKeyAuth]
[Route("[controller]")]
public class BaseController
{
}
