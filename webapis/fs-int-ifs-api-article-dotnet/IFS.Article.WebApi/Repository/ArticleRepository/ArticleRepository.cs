using IFS.Article.WebApi.Infrastructure.Managers.Interfaces;
using System.Text.Json;
using System.Text;
using IFS.Article.WebApi.Repository.ArticleRepository.Interfaces;
using IFS.Article.WebApi.DataTransferObjects;
using Serilog;
using IFS.Article.WebApi.Repository.Exceptions;

namespace IFS.Article.WebApi.Repository.ArticleRepository
{
    public class ArticleRepository : IArticleRepository
    {
        private readonly IHttpClientManager _clientManager;
        private readonly string IFSHttpClient = "IFSHttpClient";

        public ArticleRepository(IHttpClientManager clientManager)
        {
            _clientManager = clientManager;
        }

        public async Task<Article> CreateArticleAsync(ArticleDto articleDto)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
            var httpContent = new StringContent(JsonSerializer.Serialize(articleDto), Encoding.UTF8, "application/json");

            var result = await httpClient.PostAsync($"WorkTaskHandling.svc/JtTaskSet(TaskSeq={articleDto.TaskSeq})/WorkTaskSalesLineArray", httpContent);
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var articleResponse = JsonSerializer.Deserialize<Article>(stringResult);
                return articleResponse;
            }

            throw new IfsCustomException(nameof(CreateArticleAsync) + stringResult);
        }

        public async Task<ArticleResponse> GetArticleAsync(ArticleDto articleDto)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"WorkTaskHandling.svc/JtTaskSet(TaskSeq={articleDto.TaskSeq})/WorkTaskSalesLineArray?$filter=Cf_C_Sales_Integration_Id eq '{articleDto.Cf_C_Sales_Integration_Id}'");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode) 
            {
                var articleResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<ArticleResponse>(stringResult);
                return articleResponse;
            } 
            
            throw new IfsCustomException(nameof(GetArticleAsync) + stringResult);
        }

        public async Task<LineDescriptionResponse> GetLineDescriptionAsync(ArticleDto articleDto)
        {
            var httpClient = _clientManager.GetHttpClient(IFSHttpClient);

            var result = await httpClient.GetAsync($"WorkTaskHandling.svc/GetLineDescription(SalesPartNo='{articleDto.SalesPartNo}',SalesPartSite='{articleDto.SalesPartSite}')");
            var stringResult = result.Content.ReadAsStringAsync().Result;

            if (result.IsSuccessStatusCode)
            {
                var lineDescriptionResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<LineDescriptionResponse>(stringResult);
                return lineDescriptionResponse;
            }

            if (result.StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                Log.Warning("IFS.Article.WebApi - ArticleRepository - GetLineDescriptionFromIfsAsync - Warning: Could not find LineDescription for object in IFS {@Object}", articleDto);
                return new LineDescriptionResponse();
            }

            throw new IfsCustomException(nameof(GetLineDescriptionAsync) + stringResult);
        }
    }
}
