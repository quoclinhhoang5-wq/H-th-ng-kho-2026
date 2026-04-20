using Microsoft.EntityFrameworkCore;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public int MinQuantity { get; set; } = 10;
    public int SoldPerDay { get; set; } = 2; 
}

