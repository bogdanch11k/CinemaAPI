using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CinemaAPI.Data;
using CinemaAPI.Models;
using CinemaAPI.DTOs.Tickets;

namespace CinemaAPI.Controllers
{
    [Route("api/tickets")]
    [ApiController]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> BuyTicket(TicketCreateDto request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim);

            var movie = await _context.Movies.FindAsync(request.MovieId);
            if (movie == null)
            {
                return NotFound();
            }

            var ticket = new Ticket
            {
                UserId = userId,
                MovieId = request.MovieId,
                PurchaseDate = DateTime.UtcNow,
                Status = "Active"
            };

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            return Ok(ticket);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _context.Tickets
                .Include(t => t.User)
                .Include(t => t.Movie)
                .ToListAsync();

            return Ok(tickets);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserTickets()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim);

            var tickets = await _context.Tickets
                .Include(t => t.Movie)
                .Where(t => t.UserId == userId)
                .ToListAsync();

            return Ok(tickets);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelTicket(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(userIdClaim);
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }

            if (ticket.UserId != userId && userRole != "Admin")
            {
                return Forbid();
            }

            ticket.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return Ok(ticket);
        }
    }
}