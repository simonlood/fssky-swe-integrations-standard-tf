using IFS.Article.WebApi.DataTransferObjects;

namespace IFS.Article.WebApi.Repository.ArticleRepository.Interfaces
{
    public interface IArticleRepository
    {
        Task<Article> CreateArticleAsync(ArticleDto articleDto);
        Task<ArticleResponse> GetArticleAsync(ArticleDto articleDto);
        Task<LineDescriptionResponse> GetLineDescriptionAsync(ArticleDto articleDto);
    }
}
