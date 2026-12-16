using GroceryStore.Git.Models;

namespace GroceryStore.Git.Services;

public sealed class OrderJournal
{
    private readonly List<OrderStatusHistory> _history = new();

    public OrderJournal(int number, OrderStatus initialStatus, string? comment = null, DateTime? changedAt = null)
    {
        Number = number;
        Status = initialStatus;
        _history.Add(new OrderStatusHistory
        {
            Status = initialStatus,
            ChangedAt = changedAt ?? DateTime.Now,
            Comment = comment ?? "Заказ оформлен"
        });
    }

    public int Number { get; }

    public OrderStatus Status { get; private set; }

    public IReadOnlyList<OrderStatusHistory> History => _history;

    public bool TryChange(OrderStatus next, string? comment = null, DateTime? changedAt = null)
    {
        if (!OrderStatusFlow.CanTransition(Status, next))
        {
            return false;
        }

        if (Status == next)
        {
            return true;
        }

        Status = next;
        _history.Add(new OrderStatusHistory
        {
            Status = next,
            ChangedAt = changedAt ?? DateTime.Now,
            Comment = comment
        });
        return true;
    }
}
