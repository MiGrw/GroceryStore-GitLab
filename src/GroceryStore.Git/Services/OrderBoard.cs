using GroceryStore.Git.Models;

namespace GroceryStore.Git.Services;

public sealed class OrderBoard
{
    private readonly object _sync = new();
    private readonly List<OrderJournal> _orders = new();

    public OrderBoard()
    {
        _orders.Add(new OrderJournal(1, OrderStatus.Created));
        _orders.Add(new OrderJournal(2, OrderStatus.Created));

        var start = DateTime.Now.AddMinutes(-25);
        var delivered = new OrderJournal(3, OrderStatus.Created, "Заказ оформлен", start);
        delivered.TryChange(OrderStatus.Paid, "Оплата картой", start.AddMinutes(2));
        delivered.TryChange(OrderStatus.Assembling, "Сборка заказа", start.AddMinutes(7));
        delivered.TryChange(OrderStatus.Delivering, "Передан в доставку", start.AddMinutes(12));
        delivered.TryChange(OrderStatus.Delivered, "Заказ доставлен", start.AddMinutes(18));
        _orders.Add(delivered);
    }

    public string? LastMessage { get; private set; }

    public string LastMessageKind { get; private set; } = "ok";

    public IReadOnlyList<OrderJournal> GetOrders()
    {
        lock (_sync)
        {
            return _orders.ToList();
        }
    }

    public OrderJournal? Find(int number)
    {
        lock (_sync)
        {
            return _orders.FirstOrDefault(order => order.Number == number);
        }
    }

    public bool TryChange(int number, OrderStatus next, string? comment, DateTime? changedAt = null)
    {
        lock (_sync)
        {
            var order = _orders.FirstOrDefault(item => item.Number == number);
            return order is not null && order.TryChange(next, comment, changedAt);
        }
    }

    public void SetMessage(string message, string kind)
    {
        lock (_sync)
        {
            LastMessage = message;
            LastMessageKind = kind;
        }
    }
}
