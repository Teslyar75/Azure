using System.Net.Http.Headers;
using System.Text.Json;

namespace VisionImageApp.Services;

/// <summary>Сервис анализа изображения через Azure AI Vision (REST Image Analysis).</summary>
public class VisionAnalysisService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<VisionAnalysisService> _logger;

    public VisionAnalysisService(HttpClient http, IConfiguration config, ILogger<VisionAnalysisService> logger)
    {
        _http = http;
        _config = config;
        _logger = logger;
    }

    /// <summary>Описание (caption) и теги. Используется API features=caption,tags.</summary>
    public async Task<VisionAnalysisResult> AnalyzeAsync(Stream imageStream, CancellationToken cancellationToken = default)
    {
        var endpoint = _config["AzureVision:Endpoint"]?.Trim().TrimEnd('/');
        var key = _config["AzureVision:Key"];
        if (string.IsNullOrWhiteSpace(endpoint) || string.IsNullOrWhiteSpace(key))
            throw new InvalidOperationException("Задайте AzureVision:Endpoint и AzureVision:Key в appsettings.json или User Secrets.");

        // RU: Тіло запиту — сирі байти зображення; ключ у заголовку Ocp-Apim-Subscription-Key (підписка Cognitive Services).
        // См. Image Analysis REST API: https://learn.microsoft.com/azure/ai-services/computer-vision/how-to/image-analysis
        var apiVersion = _config["AzureVision:ApiVersion"] ?? "2024-02-01";
        var url =
            $"{endpoint}/computervision/imageanalysis:analyze?api-version={Uri.EscapeDataString(apiVersion)}&features=caption,tags";

        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.TryAddWithoutValidation("Ocp-Apim-Subscription-Key", key);
        request.Content = new StreamContent(imageStream);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Vision API error {Status}: {Body}", response.StatusCode, json);
            throw new InvalidOperationException($"Vision API: {(int)response.StatusCode} {response.ReasonPhrase}. {json}");
        }

        return ParseResponse(json);
    }

    // RU: Структура JSON залежить від api-version; captionResult / tagsResult — типові поля для features=caption,tags.
    private static VisionAnalysisResult ParseResponse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        string? caption = null;
        double? captionConf = null;
        if (root.TryGetProperty("captionResult", out var cap) && cap.ValueKind == JsonValueKind.Object)
        {
            if (cap.TryGetProperty("text", out var t))
                caption = t.GetString();
            if (cap.TryGetProperty("confidence", out var c) && c.TryGetDouble(out var cd))
                captionConf = cd;
        }

        var tags = new List<VisionTag>();
        if (root.TryGetProperty("tagsResult", out var tagsEl) && tagsEl.ValueKind == JsonValueKind.Object
            && tagsEl.TryGetProperty("values", out var values) && values.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in values.EnumerateArray())
            {
                var name = item.TryGetProperty("name", out var n) ? n.GetString() : null;
                double conf = 0;
                if (item.TryGetProperty("confidence", out var confProp) && confProp.TryGetDouble(out var d))
                    conf = d;
                if (!string.IsNullOrEmpty(name))
                    tags.Add(new VisionTag(name, conf));
            }
        }

        return new VisionAnalysisResult(caption, captionConf, tags);
    }
}

public sealed record VisionTag(string Name, double Confidence);

public sealed record VisionAnalysisResult(string? Caption, double? CaptionConfidence, IReadOnlyList<VisionTag> Tags);
