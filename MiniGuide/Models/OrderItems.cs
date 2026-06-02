namespace MiniGuide.Models;

public class OrderItems
{
    public int Id { get; set; }
    
    public int OrderId { get; set; }
    public virtual Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;
}