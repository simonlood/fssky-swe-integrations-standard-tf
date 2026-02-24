using System.Text.Json.Serialization;

namespace TechApp.Domain.ErrorMessages;

public partial class IfsDbErrorMessage
{
    [JsonPropertyName("errorMessage")]
    public IfsDbErrorMessage ErrorMessage { get; set; }

    public IfsDbErrorMessage()
    {
        ErrorMessage = new IfsDbErrorMessage();
    }
}
