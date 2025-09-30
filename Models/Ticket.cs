using System;

namespace Ticked_managment.Models;

public enum TicketStatus
{
    open,
    inprogress,
    closed
}
public class Ticket
{
    public int TicketId { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public TicketStatus TicketStatus { get; set; }
}
