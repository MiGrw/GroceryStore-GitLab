namespace GroceryStore.Git.Models;

public sealed class OrderStatusHistory
{
    public OrderStatus Status { get; init; }

    public DateTime ChangedAt { get; init; } = DateTime.Now;

    public string? Comment { get; init; }
}
