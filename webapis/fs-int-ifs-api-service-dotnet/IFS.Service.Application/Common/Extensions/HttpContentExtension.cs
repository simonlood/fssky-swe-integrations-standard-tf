using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.IFSCustom;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IFS.Service.Infrastructure.Extension;

public static class HttpContentExtension
{
    /// <summary>
    /// Handles the HTTP response from an httpclient. Parsing it into the desired type or returns failure.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the response into.</typeparam>
    /// <param name="result">The HttpResponseMessage to handle.</param>
    /// <param name="methodName">The name of the method calling this extension method.</param>
    /// <returns>A Result object containing either the deserialized response or an error. Result wrapped in failure/success</returns>
    public static async Task<Result<T>> HandleResponseDefaultOrFailure<T>(
        this HttpResponseMessage result,
        string methodName)
        where T : class, new()
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IFSDBErrorMatch(stringResult)
            ? Result<T>.Failure(CreateIfsDBError(stringResult))
            : Result<T>.Failure(IFSCustomErrors
                .CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        JsonElement jsonValue = JsonHelper.GetJsonValue(stringResult, "value");
        var response = JsonSerializer.Deserialize<T>(jsonValue);

        if (response is null)
        {
            return Result<T>.Success(new());
        }

        return Result<T>.Success(response);
    }

    /// <summary>
    /// Handles the HTTP response from an httpclient and fetchs a field
    /// </summary>
    public static async Task<Result<string>> HandleResponseAndGetFieldOrFailure(
        this HttpResponseMessage result,
        string fieldName,
        string methodName)
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IFSDBErrorMatch(stringResult)
            ? Result<string>.Failure(CreateIfsDBError(stringResult))
            : Result<string>.Failure(IFSCustomErrors
                .CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        string fieldValue = JsonHelper.GetJsonValue(stringResult, fieldName).ToString();
        return Result<string>.Success(fieldValue);
    }

    /// <summary>
    /// Handles the HTTP response from an HttpClient when the expected result is a string.
    /// </summary>
    /// <param name="result">The HttpResponseMessage to handle.</param>
    /// <param name="methodName">The name of the method calling this handler.</param>
    /// <returns>A Result object containing string with reason phrase or an error. Result wrapped in failure/success.</returns>
    public static async Task<Result<string>> HandleStringResponseOrFailure(
        this HttpResponseMessage result,
        string methodName)
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IFSDBErrorMatch(stringResult)
            ? Result<string>.Failure(CreateIfsDBError(stringResult))
            : Result<string>.Failure(IFSCustomErrors
                .CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        return Result<string>.Success(result.ReasonPhrase ?? "Success");
    }

    public static Error CreateIfsDBError(string stringResult)
    {
        IFSDBErrorMessage? ifsError = JsonSerializer.Deserialize<IFSDBErrorMessage>(stringResult);
        return new Error("IFSError", IfsDbErrorMsg: (ifsError));
    }

    public static bool IFSDBErrorMatch(string stringResult)
    {
        string pattern = @"{""error"":{""code"":""([^""]+)"",""message"":""([^""]+)"",""details"":\[(.*?)\]}}";
        Match match = Regex.Match(stringResult, pattern);
        if (match.Success)
        {
            return true;
        }
        return false;
    }


}