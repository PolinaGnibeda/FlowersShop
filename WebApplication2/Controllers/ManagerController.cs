using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ManagerController : Controller
    {
        public readonly AppDbContext _context;

        public ManagerController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders.Include(c => c.Client).Include(c => c.OrderItems)
                .ThenInclude(c => c.Product).OrderByDescending(c => c.CreatedAt).ToArrayAsync();

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrdersStatus(int orderId, string status)
        {
            var orser = await _context.Orders.FindAsync(orderId);
            if (orderId != null)
            {
                orser.Status = status;
                orser.ManagerId = HttpContext.Session.GetInt32("UserId");
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Orders");
        }

        public async Task<IActionResult> Products()
        {
            ViewBag.Categories = await _context.Categories.ToListAsync();

            var products = await _context.Products.Include(p => p.Category).Include(p => p.Stock)
                .OrderBy(p => p.Id).ToListAsync();

            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(int categoriId, string name, string description, string composition, decimal price, string photoUrl, int initialStock)
        {
            if (!string.IsNullOrEmpty(name) && price > 0)
            {
                var product = new Product
                {
                    CategoryId = categoriId,
                    Name = name,
                    Description = description,
                    Composition = composition,
                    Price = price,
                    PhotoUrl = string.IsNullOrEmpty(photoUrl) ? "/images/1.jpg" : photoUrl,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                _context.SaveChangesAsync();


                _context.Stocks.Add(new Stock
                {
                    ProductId = product.Id,
                    Quantity = initialStock,
                    MinQuantity = 2,
                    UpdatedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Prosucts");

        }

        public async Task<IActionResult> Stock()
        {
            var stock = await _context.Stocks.Include(c => c.Product)
                .OrderBy(c => c.ProductId).ToListAsync();

            ViewBag.Movements = await _context.StockMovements.Include(c => c.Product)
                .Include(c => c.User).OrderByDescending(c => c.CreatedAt).Take(15).ToListAsync();

            return View(stock);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int productId, int newQuantity, int minQuantity, string comment)
        {
            var stock = await _context.Stocks.FirstOrDefaultAsync(c => c.ProductId == productId);
            if (stock != null)
            {
                int dif = newQuantity - stock.Quantity;
                stock.Quantity = newQuantity;
                stock.MinQuantity = minQuantity;
                stock.UpdatedAt = DateTime.UtcNow;

                if(dif !=0)
                {
                    var mansgerid = HttpContext.Session.GetInt32("UserId") ?? 2;
                    _context.StockMovements.Add(new StockMovement
                    {
                        ProductId = productId,
                        UserId = mansgerid,
                        Type = dif > 0 ? "purchase" : "write_off",
                        QuantityChange = dif,
                        Comment = string.IsNullOrEmpty(comment) ? "Корректировка остатка" : comment,
                        CreatedAt = DateTime.UtcNow
                    });
                    
                }
               await _context.SaveChangesAsync();
            } 
            return RedirectToAction("Stock");
        }

        public async Task<IActionResult> Clients()
        {
            var clients = await _context.Users
                .Include(u => u.Role)
        .Where(u => u.RoleId == 3)
                .ToListAsync();

            ViewBag.Orders = await _context.Orders.ToListAsync();

            return View(clients);
        }
    }
}
