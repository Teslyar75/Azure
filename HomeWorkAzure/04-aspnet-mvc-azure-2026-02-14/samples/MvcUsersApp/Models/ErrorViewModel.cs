namespace MvcUsersApp.Models;

/// <summary>RU: Модель для сторінки /Home/Error: показує RequestId з трейсингу (корельує логи на сервері).</summary>
public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
