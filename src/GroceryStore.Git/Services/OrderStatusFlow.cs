using GroceryStore.Git.Models;

namespace GroceryStore.Git.Services;

public static class OrderStatusFlow
{
    public static bool CanTransition(OrderStatus from, OrderStatus to)
    {
        if (from == to)
        {
            return true;
        }

        return from switch
        {
            OrderStatus.Created => to is OrderStatus.Paid or OrderStatus.Assembling,
            OrderStatus.Paid => to is OrderStatus.Assembling,
            OrderStatus.Assembling => to is OrderStatus.Delivering,
            OrderStatus.Delivering => to is OrderStatus.Delivered,
            _ => false
        };
    }
}
