using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ticket_managment.Data;
using Ticket_managment.DTOs;
using Ticket_managment.Models;
using Ticket_managment.Interfaces;
using Microsoft.AspNetCore.JsonPatch;

namespace Ticket_managment.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly ITicket _service;
        private readonly AppDbContext _context;
        public TicketsController(AppDbContext context, ITicket service)
        {
            _service = service;
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Ticket>> Create(CreateTicketDTO ticket)
        {
            if (ticket == null || !ModelState.IsValid)
            {
                return BadRequest();
            }

            var createdTicket = await _service.CreateAsync(ticket);

            return CreatedAtAction(nameof(GetById), new { Id = createdTicket.TicketId }, ticket);
        }

        [HttpGet("{Id}")]
        public async Task<ActionResult<Ticket>> GetById(int Id)
        {
            if (Id <= 0 || !ModelState.IsValid)
            {
                return BadRequest();
            }
            var getTicket = await _service.GetByIdAsync(Id);
            if (getTicket == null)
            {
                return NotFound();
            }
            return Ok(getTicket);
        }

        [HttpGet]
        public async Task<ActionResult<List<Ticket>>> GetAll()
        {
            var ticketList = await _service.GetAllAsync();
            if (!ticketList.Any())
            {
                return NoContent();
            }
            return ticketList;
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(int Id)
        {
            if (Id <= 0 || !ModelState.IsValid)
            {
                return BadRequest();
            }
            await _service.DeleteAsync(Id);
            return NoContent();
        }

        [HttpPatch]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update(int Id, JsonPatchDocument<Ticket> patchTicket)
        {
            if (patchTicket == null)
            {
                return BadRequest();
            }
            var getTicket = await _context.Ticket.FirstOrDefaultAsync(ticket => ticket.TicketId == Id);
            if (getTicket == null)
            {
                return NotFound();
            }
            patchTicket.ApplyTo(getTicket);
            return Ok(getTicket);
        }
    }
}
