using AutoMapper;
using IFS.Article.WebApi.Domain.Models;
using IFS.Article.WebApi.Domain.Services.Interfaces;
using IFS.Article.WebApi.DataTransferObjects;
using IFS.Article.WebApi.Repository.ArticleRepository.Interfaces;

namespace IFS.Article.WebApi.Domain.Services;

public class ArticleService : IArticleService
{
    private readonly IMapper _mapper;
    private readonly IArticleRepository _articleRepository;

    public ArticleService(IMapper mapper, IArticleRepository articleRepository)
    {
        _mapper = mapper;
        _articleRepository = articleRepository;
    }

    public async Task<ArticleModel> CreateArticleAsync(ArticleDto articleDto)
    {
        var article = await _articleRepository.GetArticleAsync(articleDto);

        // Article already exists
        if (article.Value.Any())
        {
            // Update article not implemented
            return new ArticleModel();
        }

        var lineDescription = await _articleRepository.GetLineDescriptionAsync(articleDto);
        articleDto.LineDescription = lineDescription.Value;

        var response = await _articleRepository.CreateArticleAsync(articleDto);
        return _mapper.Map<ArticleModel>(response);
    }
}