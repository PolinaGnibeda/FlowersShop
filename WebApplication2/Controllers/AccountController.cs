using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || user.PasswordHash != password)
            {
                ViewBag.Error = "Неверный пароль или email";
                return View();
            }

            if(user.IsBlocked)
            {
                ViewBag.Error = "Ваш аккаунт заблокирован администратором";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetInt32("UserRoleId", user.Role != null ? user.Role.Id : 3);

            switch (user.Role?.Id)
            {
                case 1:
                    return RedirectToAction("Index", "Admin");

                case 2:
                    return RedirectToAction("Index", "Manager");

                case 3:
                default:
                    return RedirectToAction("Index", "Home");
            }

        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string fullName, string email, string phone, string password)
        {
            var existinUser = await _context.Users.FirstOrDefaultAsync(c => c.Email == email);

            if (existinUser != null)
            {
                ViewBag.Error = "Пользователь с таким email уже существует";
                return View();
            }

            var clientRole = await _context.Roles.FirstOrDefaultAsync(c => c.Id == 3);

            int? roleId = clientRole?.Id;

            var newUser = new User
            {
                FullName = fullName,
                Email = email,
                Phone = phone,
                PasswordHash = password,
                RoleId = roleId.Value,
                IsBlocked = false,
                CreatedAt = DateTime.UtcNow,
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userid = HttpContext.Session.GetInt32("UserId");
            if(userid == null)
            {
                return RedirectToAction("Login");
            }

            var user = await _context.Users.Include(c => c.Role).FirstOrDefaultAsync(u => u.Id == userid);
            if (user == null)
            {
                return RedirectToAction("Login");
            }
            return View(user);


        }

        [HttpGet]
        public async Task<IActionResult> Orders()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login");
            }

            var orders= await _context.Orders.Where(c => c.ClientId == userId).Include(c => c.OrderItems).ThenInclude(c => c.Product).OrderByDescending(c => c.CreatedAt).ToListAsync();

            return View(orders);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

    }
}
