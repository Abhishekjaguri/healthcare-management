using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Application.Features.Patients;
using Microsoft.Extensions.Options;

namespace HealthCare.Infrastructure.Ai;

public class GeminiPatientExtractor(HttpClient http, IOptions<AiSettings> options) : IPatientExtractor
{
    private const string DeveloperUrl = "https://generativelanguage.googleapis.com/v1beta/models";
    private const string VertexUrl = "https://aiplatform.googleapis.com/v1/publishers/google/models";

    private const string Prompt = """
        Extract patient registration details from the input below.
        Reply with only one JSON object using these keys: firstName, lastName, dateOfBirth (yyyy-MM-dd), gender (Male, Female or Other),
        phone, email, addressLine, city, state, postalCode, emergencyContactName, emergencyContactPhone.
        Use null for any value that is not present. Do not guess.
        """;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public async Task<PatientRequest> ExtractAsync(ExtractPatientRequest request, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var isVertexKey = settings.ApiKey.StartsWith("AQ.", StringComparison.Ordinal);
        var baseUrl = !string.IsNullOrWhiteSpace(settings.BaseUrl) ? settings.BaseUrl : isVertexKey ? VertexUrl : DeveloperUrl;
        var url = $"{baseUrl}/{settings.Model}:generateContent" + (isVertexKey ? $"?key={Uri.EscapeDataString(settings.ApiKey)}" : string.Empty);

        var parts = new List<object> { new { text = $"{Prompt}\n\n{request.Text}" } };
        if (!string.IsNullOrWhiteSpace(request.ImageBase64))
            parts.Add(new { inline_data = new { mime_type = request.ImageMediaType ?? "image/jpeg", data = request.ImageBase64 } });

        using var message = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(new
            {
                contents = new[] { new { role = "user", parts } },
                generationConfig = new { responseMimeType = "application/json" }
            })
        };
        if (!isVertexKey) message.Headers.Add("x-goog-api-key", settings.ApiKey);

        using var response = await http.SendAsync(message, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new AppException($"AI service error {(int)response.StatusCode}: {ReadError(body)}", 502);

        using var json = JsonDocument.Parse(body);
        var text = json.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();
        return Parse(text ?? string.Empty);
    }

    public static PatientRequest Parse(string text)
    {
        var start = text.IndexOf('{');
        var end = text.LastIndexOf('}');
        try
        {
            return start >= 0 && end > start ? JsonSerializer.Deserialize<PatientRequest>(text[start..(end + 1)], JsonOptions) ?? new() : new();
        }
        catch (JsonException)
        {
            throw new AppException("The AI response could not be read. Try again or register manually.", 502);
        }
    }

    private static string ReadError(string body)
    {
        try
        {
            var message = JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("message").GetString();
            return message is { Length: > 200 } ? message[..200] : message ?? "unknown error";
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return "unknown error";
        }
    }
}
