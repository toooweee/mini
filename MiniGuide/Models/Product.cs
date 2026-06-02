namespace MiniGuide.Models;

public class Product
{
    public int Id { get; set; }
    public int Art { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Amount { get; set; }
    public string ImagePath { get; set; } = null!;
}