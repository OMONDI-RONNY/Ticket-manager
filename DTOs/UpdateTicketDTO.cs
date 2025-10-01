using System;
using Ticket_managment.Models;

namespace Ticket_managment.DTOs;

public class UpdateTicketDTO
{
    public int TicketId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public TicketStatus TicketStatus { get; set; }
}
