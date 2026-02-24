using Newtonsoft.Json;

namespace IFS.Article.WebApi.Repository.ArticleRepository
{
    public class LineDescriptionResponse
    {
        [JsonProperty("@odata.context")]
        public string OdataContext { set; get; }
        public string Value { get; set; }
    }
}
