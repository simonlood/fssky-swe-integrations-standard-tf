using IFS.Article.WebApi.DataTransferObjects;
using IFS.Article.WebApi.Domain.Models;

namespace IFS.Article.WebApi.Domain.Services.Interfaces;

public interface IArticleService
{
    Task<ArticleModel> CreateArticleAsync(ArticleDto articleDto);
}