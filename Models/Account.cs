using System.ComponentModel.DataAnnotations;

namespace wt_lab5_5razor_vinnik.Models;

public class Account
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите владельца счёта")]
    [StringLength(100, ErrorMessage = "Не более 100 символов")]
    public string Owner { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите номер счёта")]
    [StringLength(20, ErrorMessage = "Не более 20 символов")]
    public string AccountNumber { get; set; } = string.Empty;

    [Range(0, 1_000_000_000, ErrorMessage = "Баланс должен быть от 0 до 1 000 000 000")]
    public decimal Balance { get; set; }

    [Required(ErrorMessage = "Выберите тип счёта")]
    public string AccountType { get; set; } = string.Empty;

    public bool IsActive { get; set; }
    public string Description { get; set; } = string.Empty;
}