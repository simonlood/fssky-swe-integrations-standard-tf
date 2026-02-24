using System.Text.Json.Serialization;

namespace TechApp.Domain.ErrorMessages;

public class IfsDetail
{
    [JsonPropertyName("code")]
    public object Code { get; set; }
    [JsonPropertyName("message")]
    public string Message { get; set; }

    public IfsDetail()
    {
        Code = string.Empty;
        Message = string.Empty;
    }
}
