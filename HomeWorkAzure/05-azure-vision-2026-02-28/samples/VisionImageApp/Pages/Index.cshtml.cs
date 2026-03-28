// RU: Razor Pages: OnPostAsync викликається при POST з форми (multipart). Файл читається в потік і передається в Vision без збереження на диск (мінімум PII на сервері).
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VisionImageApp.Services;

namespace VisionImageApp.Pages;

public class IndexModel : PageModel
{
    private readonly VisionAnalysisService _vision;
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(VisionAnalysisService vision, ILogger<IndexModel> logger)
    {
        _vision = vision;
        _logger = logger;
    }

    /// <summary>RU: Прив’язка до поля &lt;input type="file"&gt; у Index.cshtml (name має збігатися).</summary>
    [BindProperty]
    public IFormFile? Upload { get; set; }

    public string? Caption { get; set; }
    public double? CaptionConfidence { get; set; }
    public IReadOnlyList<VisionTag> Tags { get; set; } = Array.Empty<VisionTag>();
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    /// <summary>RU: Валідація на стороні сервера перед викликом Azure (розмір/розширення зменшують зайві запити до API).</summary>
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        if (Upload == null || Upload.Length == 0)
        {
            ErrorMessage = "Выберите файл изображения.";
            return Page();
        }

        var ext = Path.GetExtension(Upload.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp"))
        {
            ErrorMessage = "Допустимы форматы: JPG, PNG, GIF, BMP, WEBP.";
            return Page();
        }

        if (Upload.Length > 20 * 1024 * 1024)
        {
            ErrorMessage = "Размер файла не больше 20 МБ.";
            return Page();
        }

        try
        {
            // RU: Потік одноразовий; не копіюємо у MemoryStream, якщо файл уже прийнятий у буфер Kestrel (для великих файлів у проді варто ліміти в Program.cs).
            await using var stream = Upload.OpenReadStream();
            var result = await _vision.AnalyzeAsync(stream, cancellationToken);
            Caption = result.Caption;
            CaptionConfidence = result.CaptionConfidence;
            Tags = result.Tags;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Vision analysis failed");
            ErrorMessage = ex.Message;
        }

        return Page();
    }
}
