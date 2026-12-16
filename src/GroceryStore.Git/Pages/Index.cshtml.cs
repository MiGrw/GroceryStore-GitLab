using GroceryStore.Git.Models;
using GroceryStore.Git.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GroceryStore.Git.Pages;

public sealed class IndexModel : PageModel
{
    private readonly OrderBoard _board;

    public IndexModel(OrderBoard board)
    {
        _board = board;
    }

    public IReadOnlyList<OrderJournal> Orders { get; private set; } = Array.Empty<OrderJournal>();

    public string? Flash { get; private set; }

    public string FlashKind { get; private set; } = "ok";

    public void OnGet()
    {
        Orders = _board.GetOrders();
        Flash = _board.LastMessage;
        FlashKind = _board.LastMessageKind;
    }

    public IActionResult OnPostTransition(int orderNumber, OrderStatus nextStatus)
    {
        var order = _board.Find(orderNumber);
        if (order is null)
        {
            _board.SetMessage("Заказ не найден.", "error");
        }
        else
        {
            var previous = order.Status;
            var comment = nextStatus switch
            {
                OrderStatus.Paid => "Оплата картой",
                OrderStatus.Assembling => "Сборка заказа",
                OrderStatus.Delivering => "Передан в доставку",
                OrderStatus.Delivered => "Заказ доставлен",
                OrderStatus.Cancelled => "Отменён покупателем",
                _ => null
            };

            if (_board.TryChange(orderNumber, nextStatus, comment))
            {
                _board.SetMessage(
                    $"Заказ №{orderNumber}: переход «{previous.GetDisplayName()}» → " +
                    $"«{nextStatus.GetDisplayName()}» выполнен.", "ok");
            }
            else
            {
                _board.SetMessage(
                    $"Заказ №{orderNumber}: переход «{previous.GetDisplayName()}» → " +
                    $"«{nextStatus.GetDisplayName()}» запрещён правилами.", "error");
            }
        }

        Orders = _board.GetOrders();
        Flash = _board.LastMessage;
        FlashKind = _board.LastMessageKind;
        return Page();
    }

    public static IReadOnlyList<OrderStatus> OtherStatuses(OrderStatus current) =>
        Enum.GetValues<OrderStatus>()
            .Where(status => status != current)
            .ToList();

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        OrderStatusFlow.CanTransition(from, to);

    public static string ActionLabel(OrderStatus status) => status switch
    {
        OrderStatus.Created => "Создать",
        OrderStatus.Paid => "Оплатить",
        OrderStatus.Assembling => "Собирать",
        OrderStatus.Delivering => "В доставку",
        OrderStatus.Delivered => "Доставить",
        OrderStatus.Cancelled => "Отменить",
        _ => status.GetDisplayName()
    };

    public static string StatusCss(OrderStatus status) => status switch
    {
        OrderStatus.Created => "created",
        OrderStatus.Paid => "paid",
        OrderStatus.Assembling => "assembling",
        OrderStatus.Delivering => "delivering",
        OrderStatus.Delivered => "delivered",
        OrderStatus.Cancelled => "cancelled",
        _ => "created"
    };
}
