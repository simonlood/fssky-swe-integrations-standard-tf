using System.Text.Json;
using System.Text.RegularExpressions;
using TechApp.Application.Common.Errors;
using TechApp.Application.Common.Helpers;
using TechApp.Domain.Abstractions;
using TechApp.Domain.ErrorMessages;

namespace TechApp.Application.Common.Extensions;

public static class HttpContentExtensions
{
    public static async Task<Result<T>> HandleResponseDefaultOrFailure<T>(
        this HttpResponseMessage result,
        string methodName
        ) where T : class, new()
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IfsDbErrorMatch(stringResult)
                ? Result<T>.Failure(CreateIfsDbError(stringResult))
                : Result<T>.Failure(IfsCustomError.CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        var jsonValue = JsonHelper.GetJsonValue(stringResult, "value");
        var response = JsonSerializer.Deserialize<T>(jsonValue);

        if (response is null)
        {
            return Result<T>.Success(new());
        }

        return Result<T>.Success(response);
    }

    public static async Task<Result<string>> HandleResponseAndGetFieldOrFailure(
        this HttpResponseMessage result,
        string fieldName,
        string methodName
        )
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IfsDbErrorMatch(stringResult)
                ? Result<string>.Failure(CreateIfsDbError(stringResult))
                : Result<string>.Failure(IfsCustomError.CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        var fieldValue = JsonHelper.GetJsonValue(stringResult, fieldName).ToString();

        return Result<string>.Success(fieldValue);
    }

    public static async Task<Result<object?>> HandleNoContentOrFailure(
    this HttpResponseMessage result,
    string methodName
    )
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IfsDbErrorMatch(stringResult)
                ? Result<object?>.Failure(CreateIfsDbError(stringResult))
                : Result<object?>.Failure(IfsCustomError.CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        return Result<object?>.Success(null);
    }

    public static async Task<Result<string>> HandleStringResponseOrFailure(
    this HttpResponseMessage result,
    string methodName)
    {
        var stringResult = await result.Content.ReadAsStringAsync();

        if (!result.IsSuccessStatusCode)
        {
            return IfsDbErrorMatch(stringResult)
            ? Result<string>.Failure(CreateIfsDbError(stringResult))
            : Result<string>.Failure(IfsCustomError.CreateError($"Method: {methodName}. Error: {stringResult}"));
        }

        return Result<string>.Success(result.ReasonPhrase ?? "Success");
    }

    public static bool IfsDbErrorMatch(string stringResult)
    {
        string pattern = @"{""error"":{""code"":""([^""]+)"",""message"":""([^""]+)"",""details"":\[(.*?)\]}}";
        Match match = Regex.Match(stringResult, pattern);
        
        if (match.Success)
        {
            return true;
        }

        return false;
    }

    public static Error CreateIfsDbError(string stringResult)
    {
        IfsDbErrorMessage? ifsError = JsonSerializer.Deserialize<IfsDbErrorMessage>(stringResult);

        return new Error("IFSError", IfsDbErrorMessage: (ifsError));
    }
}
