using Newtonsoft.Json;

namespace IFS.Article.WebApi.Repository.ArticleRepository
{
    public class ArticleResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public List<Article> Value { get; set; }
    }
}
