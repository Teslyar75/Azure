using System.ComponentModel.DataAnnotations;

namespace MvcUsersApp.Models;

/// <summary>Пользователь для карточек на главной (таблица Users).</summary>
public class AppUser
{
    public int Id { get; set; }

    [Display(Name = "Никнейм")]
    [MaxLength(120)]
    public string Nickname { get; set; } = string.Empty;

    [Display(Name = "Статус")]
    [MaxLength(200)]
    public string Status { get; set; } = string.Empty;

    [Display(Name = "Дата рождения")]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Display(Name = "Дата регистрации")]
    public DateTime RegistrationDate { get; set; }

    [Display(Name = "Последний вход")]
    public DateTime LastLogin { get; set; }
}
