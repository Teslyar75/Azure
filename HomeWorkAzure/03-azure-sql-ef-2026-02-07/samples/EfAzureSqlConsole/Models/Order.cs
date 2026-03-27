using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfAzureSqlConsole.Models;

/// <summary>Таблиця «Замовлення». Зв'язок: Замовлення.CustomerId → Замовники.Id.</summary>
[Table("Замовлення")]
public class Order
{
    public int Id { get; set; }

    /// <summary>Зовнішній ключ на таблицю «Замовники».</summary>
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public DateTime OrderDate { get; set; }
}
