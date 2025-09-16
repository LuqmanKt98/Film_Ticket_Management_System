using FilmTicketApp.Data;
using FilmTicketApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Linq;

namespace FilmTicketApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDBContext _context;

        public AdminController(AppDBContext context)
        {
            _context = context;
        }

        // Redirect to unified login - no separate admin login needed
        public IActionResult Login()
        {
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        // Helper method to hash password
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "FilmTicketSalt"));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Helper method to verify password
        private bool VerifyPassword(string password, string hash)
        {
            var passwordHash = HashPassword(password);
            return passwordHash == hash;
        }

        // Debug action to check TicketReservations data
        [HttpGet]
        public async Task<IActionResult> DebugTickets()
        {
            var tickets = await _context.TicketReservations
                .Include(t => t.Seat)
                .Include(t => t.Session)
                .ThenInclude(s => s.Movie)
                .Include(t => t.Session)
                .ThenInclude(s => s.Cinema)
                .ToListAsync();

            return View(tickets);
        }

        [HttpGet]
        public async Task<IActionResult> DebugCounts()
        {
            var totalSeats = await _context.Seats.CountAsync();
            var occupiedSeats = await _context.TicketReservations
                .Select(t => t.SeatId)
                .Distinct()
                .CountAsync();
            var totalReservations = await _context.TicketReservations.CountAsync();
            
            var result = new {
                TotalSeats = totalSeats,
                OccupiedSeats = occupiedSeats,
                AvailableSeats = totalSeats - occupiedSeats,
                TotalReservations = totalReservations
            };
            
            return Json(result);
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var model = new FilmTicketApp.ViewModels.AdminDashboardViewModel();
            
            // Get total reservations
            model.TotalReservations = await _context.TicketReservations.CountAsync();
            
            // Get today's reservations
            var today = DateTime.Today;
            model.TodayReservations = await _context.TicketReservations
                .Where(tr => tr.ReservationDate.Date == today)
                .CountAsync();
            
            // Get total revenue
            model.TotalRevenue = await _context.TicketReservations
                .SumAsync(tr => tr.TotalAmount);
            
            // Get today's revenue
            model.TodayRevenue = await _context.TicketReservations
                .Where(tr => tr.ReservationDate.Date == today)
                .SumAsync(tr => tr.TotalAmount);
            
            // Get seat statistics
            var totalSeats = await _context.Seats.CountAsync();
            var occupiedSeats = await _context.TicketReservations
                .Select(tr => tr.SeatId)
                .Distinct()
                .CountAsync();
            var availableSeats = totalSeats - occupiedSeats;
            
            // Debug output
            Console.WriteLine($"Debug - Total Seats: {totalSeats}, Occupied Seats: {occupiedSeats}, Available Seats: {availableSeats}");
            Console.WriteLine($"Debug - Total Reservations: {model.TotalReservations}");
            
            model.SeatStats = new FilmTicketApp.ViewModels.SeatAvailabilityViewModel
            {
                TotalSeats = totalSeats,
                AvailableSeats = availableSeats,
                OccupiedSeats = occupiedSeats
            };
            
            return View(model);
        }

        // GET: Admin/ManageTickets
        public async Task<IActionResult> ManageTickets(string searchTerm, int? sessionId)
        {
            var query = _context.TicketReservations
                .Include(tr => tr.Seat)
                .Include(tr => tr.TicketType)
                .Include(tr => tr.Session)
                    .ThenInclude(s => s.Cinema)
                .Include(tr => tr.Session)
                    .ThenInclude(s => s.Movie)
                .AsQueryable();

            // Filter by search term (customer email or movie title)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(tr => tr.CustomerEmail.Contains(searchTerm) ||
                                         tr.Session.Movie.Title.Contains(searchTerm));
                ViewBag.SearchTerm = searchTerm;
            }

            // Filter by session
            if (sessionId.HasValue)
            {
                query = query.Where(tr => tr.SessionId == sessionId.Value);
                ViewBag.SelectedSessionId = sessionId.Value;
            }

            var tickets = await query
                .OrderByDescending(tr => tr.ReservationDate)
                .ToListAsync();

            // Get sessions for dropdown filter
            var sessions = await _context.Sessions
                .Include(s => s.Movie)
                .Include(s => s.Cinema)
                .Where(s => s.IsActive)
                .OrderBy(s => s.SessionDate)
                .ToListAsync();

            ViewBag.Sessions = sessions;
            return View(tickets);
        }

        // POST: Admin/CancelTicket
        [HttpPost]
        public async Task<IActionResult> CancelTicket(int id)
        {
            var ticket = await _context.TicketReservations.FindAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = "Ticket not found.";
                return RedirectToAction(nameof(ManageTickets));
            }

            _context.TicketReservations.Remove(ticket);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Ticket cancelled successfully.";
            return RedirectToAction(nameof(ManageTickets));
        }

        // GET: Admin/ChangePrices
        public async Task<IActionResult> ChangePrices()
        {
            var ticketTypes = await _context.TicketTypes.ToListAsync();
            var model = new FilmTicketApp.ViewModels.ChangePricesViewModel
            {
                TicketTypes = ticketTypes.Select(t => new FilmTicketApp.ViewModels.TicketTypePriceUpdate
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Category = t.Category,
                    Is3D = t.Is3D,
                    IsReduced = t.IsReduced,
                    CurrentPrice = t.Price,
                    NewPrice = t.Price
                }).ToList()
            };
            return View(model);
        }

        // POST: Admin/ChangePrices
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePrices(FilmTicketApp.ViewModels.ChangePricesViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // For AJAX requests, return JSON with validation errors
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Json(new { success = false, message = string.Join(", ", errors) });
                }
                return View(model);
            }

            try
            {
                foreach (var ticketType in model.TicketTypes)
                {
                    var existingTicketType = await _context.TicketTypes.FindAsync(ticketType.Id);
                    if (existingTicketType != null)
                    {
                        existingTicketType.Price = ticketType.NewPrice;
                        _context.Update(existingTicketType);
                    }
                }

                await _context.SaveChangesAsync();
                
                // For AJAX requests, return JSON response
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = true, message = "Ticket prices updated successfully!" });
                }
                
                TempData["SuccessMessage"] = "Ticket prices updated successfully!";
                return RedirectToAction(nameof(ChangePrices));
            }
            catch (Exception ex)
            {
                // For AJAX requests, return JSON error response
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "An error occurred while updating prices: " + ex.Message });
                }
                
                TempData["ErrorMessage"] = "An error occurred while updating prices: " + ex.Message;
                return View(model);
            }
        }

        // Method to seed admin user (for development)
        public async Task<IActionResult> SeedAdmin()
        {
            var existingAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.Email == "admin@filmticket.com");
            if (existingAdmin == null)
            {
                var admin = new Admin
                {
                    Email = "admin@filmticket.com",
                    PasswordHash = HashPassword("admin"),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };
                
                _context.Admins.Add(admin);
                await _context.SaveChangesAsync();
                
                return Json(new { success = true, message = "Admin user created successfully" });
            }
            
            return Json(new { success = false, message = "Admin user already exists" });
        }
    }
}