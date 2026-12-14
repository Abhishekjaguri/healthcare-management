using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using HealthCare.Application.Common.Exceptions;
using HealthCare.Application.Common.Interfaces;
using HealthCare.Application.Features.Patients;
using Microsoft.Extensions.Options;

namespace HealthCare.Infrastructure.Ai;

public class ClaudePatientExtractor(HttpClient http, IOptions<AiSettings> options) : IPatientExtractor
{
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
        var content = new List<object>();
        if (!string.IsNullOrWhiteSpace(request.ImageBase64))
            content.Add(new { type = "image", source = new { type = "base64", media_type = request.ImageMediaType ?? "image/jpeg", data = request.ImageBase64 } });
        content.Add(new { type = "text", text = $"{Prompt}\n\n{request.Text}" });

        using var message = new HttpRequestMessage(HttpMethod.Post, settings.Endpoint)
        {
            Content = JsonContent.Create(new { model = settings.Model, max_tokens = 1000, messages = new[] { new { role = "user", content } } })
        };
        message.Headers.Add("x-api-key", settings.ApiKey);
        message.Headers.Add("anthropic-version", "2023-06-01");

        using var response = await http.SendAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
            throw new AppException("The AI service could not process this input. Try again or register manually.", 502);

        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
        var text = json.RootElement.GetProperty("content")[0].GetProperty("text").GetString() ?? string.Empty;
        return Parse(text);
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
}
