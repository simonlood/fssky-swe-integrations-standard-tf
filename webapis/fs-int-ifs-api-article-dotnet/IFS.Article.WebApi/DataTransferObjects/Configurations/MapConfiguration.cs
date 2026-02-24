using AutoMapper;
using IFS.Article.WebApi.Domain.Models;

namespace IFS.Article.WebApi.DataTransferObjects.Configurations;

public class MapConfiguration : Profile
{
    public MapConfiguration()
    {
        CreateMap<ArticleModel, ArticleDto>();
        CreateMap<Repository.ArticleRepository.Article, ArticleModel>();
    }
}