namespace MiniGuide.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public virtual User User { get; set; } = null!;
    public virtual List<OrderItems> OrderItems { get; set; } = new();
}