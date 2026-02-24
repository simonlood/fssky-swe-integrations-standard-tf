using AutoMapper;
using IFS.Article.WebApi.DataTransferObjects;
using IFS.Article.WebApi.Domain.Services.Interfaces;
using IFS.Article.WebApi.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Article.WebApi.Controllers.v1;

[DomainApiKeyAuth]
public partial class ArticleController : BaseController
{
    private readonly IMapper _mapper;
    private readonly IArticleService _articleService;

    public ArticleController(IArticleService articleService, IMapper mapper)
    {
        _articleService = articleService;
        _mapper = mapper;
    }

    [HttpPost]
    [SwaggerOperation(Summary = "Create a new article", Description = "Create a new article in IFS")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Unexpected error occurred")]
    public async Task<IActionResult> CreateArticleAsync(ArticleDto articleDto)
    {
        try
        {
            var result = _mapper.Map<ArticleDto>(await _articleService.CreateArticleAsync(articleDto));
            return Ok(result);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}