using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_managment.Models;

public enum TicketStatus
{
    open,
    inprogress,
    closed
}
public class Ticket
{
    [Key]
    public int TicketId { get; set; }
    [Required, MaxLength(50, ErrorMessage = "Maximum length is 50")]
    public string Title { get; set; } = "";
    [Required]
    public string Description { get; set; } = "";
    public string? Assignee { get; set; }
    public TicketStatus TicketStatus { get; set; }
    [DataType(DataType.Date)]
    public DateTime ResolutionDate { get; set; }
    [Required]
    public string? AttachFile { get; set; }
}
