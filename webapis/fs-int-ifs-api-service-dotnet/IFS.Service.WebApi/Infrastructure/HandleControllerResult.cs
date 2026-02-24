using IFS.Service.Application.Common.Helpers;
using IFS.Service.Domain.Abstractions;
using System.Collections;

namespace IFS.Service.WebApi.Infrastructure;

public class HandleControllerResult()
{
    public static IResult HandleResult<TResult>(
        Result<TResult> result)
    {
        IResult res = result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Bad Request",
                type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
                extensions: new Dictionary<string, object?>
                {
                    { "errors", new[] { result.Error} }
                }
            );

        return res;
    }

    /// <summary>
    /// Overload variant with mapper where TOut is destination type
    /// If result.value is IEnumerable map each item in sequence
    /// </summary>
    public static IResult HandleResult<TResult, TMapDestination>(
        Result<TResult> result,
        IMapper mapper)
    {
        /* If result is not success return problem */
        if (!result.IsSuccess)
        {
            return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Bad Request",
            type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
            extensions: new Dictionary<string, object?>
            {
                { "errors", new[] { result.Error} }
            });
        }

        /* If result is null dont attempt any mappings  */
        if (result.Value is null)
        {
            return Results.Ok(result.Value);
        }

        /* If result is collection map each item in collection. */
        if (result.Value is IEnumerable enumerableValue)
        {
            var mappedItems = enumerableValue
                .Cast<object>()
                .Select(item => JsonHelper.JsonMapper(mapper.Map<TMapDestination>(item)));

            return Results.Ok(mappedItems);
        }

        /* If result is not collection treat it as single item */
        var mappedItem = mapper.Map<TMapDestination>(result.Value);
        return Results.Ok(JsonHelper.JsonMapper(mappedItem));
    }

    /// <summary>
    /// Overload variant to include null values
    /// </summary>
    public static IResult HandleResult<TResult, TMapDestination>(
        Result<TResult> result,
        IMapper mapper,
        bool includeNull)
    {
        /* If result is not success return problem */
        if (!result.IsSuccess)
        {
            return Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Bad Request",
            type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
            extensions: new Dictionary<string, object?>
            {
                { "errors", new[] { result.Error} }
            });
        }

        /* If result is null dont attempt any mappings  */
        if (result.Value is null)
        {
            return Results.Ok(result.Value);
        }

        /* If result is collection map each item in collection. */
        if (result.Value is IEnumerable enumerableValue)
        {
            var mappedItems = enumerableValue
                .Cast<object>()
                .Select(item => mapper.Map<TMapDestination>(item));

            return Results.Ok(mappedItems);
        }

        /* If result is not collection treat it as single item */
        var mappedItem = mapper.Map<TMapDestination>(result.Value);
        return Results.Ok(mappedItem);
    }

    /// <summary>
    /// Overload variant with custom status code for problem response
    /// </summary>
    public static IResult HandleResult<TResult, TMapDestination>(
       Result<TResult> result,
       IMapper mapper,
       int code)
    {
        /* If result is not success return problem */
        if (!result.IsSuccess)
        {
            return Results.Problem(
            statusCode: StatusCodeConverter(code),
            title: "Bad Request",
            type: "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
            extensions: new Dictionary<string, object?>
            {
                { "errors", new[] { result.Error} }
            });
        }

        /* If result is null dont attempt any mappings  */
        if (result.Value is null)
        {
            return Results.Ok(result.Value);
        }

        /* If result is collection map each item in collection. */
        if (result.Value is IEnumerable enumerableValue)
        {
            var mappedItems = enumerableValue
                .Cast<object>()
                .Select(item => JsonHelper.JsonMapper(mapper.Map<TMapDestination>(item)));

            return Results.Ok(mappedItems);
        }

        /* If result is not collection treat it as single item */
        var mappedItem = mapper.Map<TMapDestination>(result.Value);
        return Results.Ok(JsonHelper.JsonMapper(mappedItem));
    }

    private static int StatusCodeConverter(int code) 
        => code switch
        {
            400 => StatusCodes.Status400BadRequest,
            500 => StatusCodes.Status500InternalServerError,
            _ => StatusCodes.Status400BadRequest
        };
}
