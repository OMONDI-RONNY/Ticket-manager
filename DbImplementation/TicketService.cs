using System;
using Microsoft.EntityFrameworkCore;
using Ticket_managment.Data;
using Ticket_managment.DTOs;
using Ticket_managment.Interfaces;
using Ticket_managment.Models;

namespace Ticket_managment.DbImplementation;

public class TicketService : ITicket
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _envrionment;
    public TicketService(AppDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _envrionment = environment;
    }
    public async Task<Ticket> CreateAsync(CreateTicketDTO ticket)
    {
        string fileName = DateTime.Now.ToString("yyyyMMddHHmmss");
        fileName += Path.GetExtension(ticket.AttachFile.FileName);

        string filePath = _envrionment.WebRootPath + "/StaticFiles/TicketFiles/" + fileName;
        using (var stream = System.IO.File.Create(filePath))
        {
            await ticket.AttachFile.CopyToAsync(stream);
        }
        var createdTicket = new Ticket()
        {
            AttachFile = fileName,
            Title = ticket.Title,
            Description = ticket.Description,
            Assignee = ticket.Assignee,
            ResolutionDate = ticket.ResolutionDate
        };

        await _context.AddAsync(createdTicket);
        await _context.SaveChangesAsync();

        return createdTicket;
    }
    public Task<Ticket> GetByIdAsync(int Id)
    {
        var getTicket = _context.Ticket.FirstOrDefaultAsync(id => id.TicketId == Id);
        return getTicket!;
    }
    public async Task<List<Ticket>> GetAllAsync()
    {
        var ticketList = await _context.Ticket.ToListAsync();
        return ticketList;
    }
    public Task<Ticket> UpdateAsync(int Id, UpdateTicketDTO ticket)
    {
        throw new NotImplementedException();
    }
    public async Task DeleteAsync(int Id)
    {
        var getTicket = await GetByIdAsync(Id);
        _context.Ticket.Remove(getTicket);
        await _context.SaveChangesAsync();
    }
}
