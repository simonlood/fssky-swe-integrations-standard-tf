using System.Text.Json.Serialization;

namespace TechApp.Domain.ErrorMessages;

public class IfsError
{
    [JsonPropertyName("code")]
    public object Code { get; set; }
    [JsonPropertyName("message")]
    public string Message { get; set; }
    [JsonPropertyName("details")]
    public List<IfsDetail> Details { get; set; }

    public IfsError()
    {
        Code = string.Empty;
        Message = string.Empty;
        Details = [];
    }
}
