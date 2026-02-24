using System.Text.Json.Nodes;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;

namespace TechApp.Application.Common.Helpers;

public class JsonHelper
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    public static JsonElement GetJsonValue(string jsonString, string propertyName)
    {
        try
        {
            JsonDocument json = JsonDocument.Parse(jsonString);

            bool propertyNameExist = json.RootElement
                .TryGetProperty(propertyName, out JsonElement value);

            return propertyNameExist ? value : json.RootElement;
        }
        catch (JsonException)
        {
            return new JsonElement();
        }
    }

    public static async Task<string> SerializeFromClassAsync<T>(T input)
        where T : class
    {
        string json = string.Empty;
        using (var stream = new MemoryStream())
        {
            await JsonSerializer.SerializeAsync(stream, input, input.GetType(), _jsonOptions);
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            json = await reader.ReadToEndAsync();
        }
        return json;
    }

    /// <summary>
    /// Maps properties to a JsonObject and skips null values or empty strings. 
    /// Use this method only for mapping outgoing Dtos.
    /// </summary>
    /// <typeparam name="T">Type of the object to map.</typeparam>
    /// <param name="dto">Object to map to JsonObject.</param>
    /// <returns>A JsonObject containing the mapped properties.</returns>
    public static JsonObject JsonMapper<T>(T dto)
    {
        var jsonObject = new JsonObject();
        foreach (var property in typeof(T).GetProperties())
        {
            var value = property.GetValue(dto);
            if (value != null)
            {
                var stringValue = value.ToString();

                /* Property value is string skip null or empty */
                if (value.GetType() == typeof(string))
                {
                    if (!string.IsNullOrEmpty(stringValue))
                    {
                        jsonObject.Add(property.Name, stringValue);
                    }
                }

                /* Property value is double */
                if (value.GetType() == typeof(double))
                {
                    jsonObject.Add(property.Name, (double)value);
                }

                /* Property value is int */
                if (value.GetType() == typeof(int))
                {
                    jsonObject.Add(property.Name, (int)value);
                }

                /* Property value is datetime */
                if (value.GetType() == typeof(DateTime))
                {
                    jsonObject.Add(property.Name, (DateTime)value);
                }

                /* Property value is DateOnly */
                if (value.GetType() == typeof(DateOnly))
                {
                    var dateOnly = (DateOnly)value;
                    jsonObject.Add(property.Name, dateOnly.ToString("yyyy-MM-dd"));
                }

                /* Property value is bytearray */
                if (value.GetType() == typeof(byte[]))
                {
                    string base64String = Convert.ToBase64String((byte[])value);
                    jsonObject.Add(property.Name, (string)base64String);
                }

                /* Add more types to the mapper */
            }
        }
        return jsonObject;
    }
}
