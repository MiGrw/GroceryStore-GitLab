using System.ComponentModel.DataAnnotations;

namespace GroceryStore.Git.Models;

public enum OrderStatus
{
    [Display(Name = "Создан")]
    Created = 1,

    [Display(Name = "Оплачен")]
    Paid = 2,

    [Display(Name = "Собирается")]
    Assembling = 3,

    [Display(Name = "В доставке")]
    Delivering = 4,

    [Display(Name = "Доставлен")]
    Delivered = 5,

    [Display(Name = "Отменён")]
    Cancelled = 6
}
