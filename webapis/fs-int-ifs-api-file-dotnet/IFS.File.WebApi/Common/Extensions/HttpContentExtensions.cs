using IFS.File.WebApi.Repository.Exceptions;
using System.Text.Json;

namespace IFS.File.WebApi.Common.Helpers;

public static class HttpContentExtensions
{
    public static async Task<T> ConvertHttpToJsonAsync<T>(this HttpContent content)
    {
        var contentStream = await content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(contentStream);
    }

    public static async Task<T> HandleResponseOrThrowException<T>(this HttpResponseMessage result, string methodName)
    {
        var stringResult = result.Content.ReadAsStringAsync().Result;
        if (result.IsSuccessStatusCode)
        {
            return await result.Content.ConvertHttpToJsonAsync<T>();
        }

        throw new IfsCustomException(methodName + stringResult);
    }
}
