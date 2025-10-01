using System;

namespace Ticket_managment.DTOs;

public class CreateTicketDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Assignee { get; set; }
    public DateTime ResolutionDate { get; set; }
    public IFormFile AttachFile { get; set; }
}
