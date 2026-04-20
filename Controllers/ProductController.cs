using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
public class ProductController : Controller
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;

        // thêm dữ liệu mẫu nếu chưa có
        if (!_context.Products.Any())
        {
            _context.Products.Add(new Product 
            { 
                Name = "Gạo", 
                Quantity = 5, 
                SoldPerDay = 2 
            });

            _context.SaveChanges();
        }
    }
}

    public IActionResult Index()
    {
        return View(_context.Products.ToList());
    }

    public IActionResult LowStock()
    {
        return View(_context.Products
            .Where(p => p.Quantity <= p.MinQuantity)
            .ToList());
    }


