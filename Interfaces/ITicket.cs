using System;
using Ticket_managment.DTOs;
using Ticket_managment.Models;

namespace Ticket_managment.Interfaces;

public interface ITicket
{
    Task<Ticket> CreateAsync(CreateTicketDTO ticket);
    Task<Ticket> GetByIdAsync(int Id);
    Task<List<Ticket>> GetAllAsync();
    Task<Ticket> UpdateAsync(int Id,UpdateTicketDTO ticket);
    Task DeleteAsync(int Id);
}
