using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
public class ShipmentController : Controller
{
    private readonly AppDbContext _context;

    public ShipmentController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Shipments.ToList());
    }
}
