using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticked_managment.Data;
using Ticked_managment.Models;

namespace Ticked_managment.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TicketsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Ticket>> Create([FromForm]Ticket ticket)
        {
            if (ticket == null)
            {
                return BadRequest();
            }
            await _context.Ticket.AddAsync(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { Id = ticket.TicketId }, ticket);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<Ticket>> GetById(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest();
            }
            var getTicket = await _context.Ticket.FirstOrDefaultAsync(id => id.TicketId == Id);
            if (getTicket == null)
            {
                return NotFound();
            }
            return Ok(getTicket);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest();
            }
            var getTicket = await _context.Ticket.FirstOrDefaultAsync(ticket => ticket.TicketId == Id);
            if (getTicket == null)
            {
                return NotFound();
            }

            _context.Ticket.Remove(getTicket);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<List<Ticket>>> GetAll()
        {
            var ticketList = await _context.Ticket.ToListAsync();
            if (!ticketList.Any())
            {
                return NoContent();
            }
            return ticketList;
        }

        [HttpPut]
        public async Task<ActionResult> Update(int Id, Ticket ticket)
        {
            if (Id != ticket.TicketId)
            {
                return BadRequest();
            }
            //var getTicket = await _context.Ticket.FirstOrDefaultAsync(Id => Id.TicketId == Id);
            var getTicket = await _context.Ticket.FirstOrDefaultAsync(ticket => ticket.TicketId == Id);
            if (getTicket == null)
            {
                return NotFound();
            }

            getTicket.Title = ticket.Title??getTicket.Title;
            getTicket.Description = ticket.Description??getTicket.Description;
            if (ticket.TicketStatus != getTicket.TicketStatus)
            {
                getTicket.TicketStatus = ticket.TicketStatus;
            }

            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
