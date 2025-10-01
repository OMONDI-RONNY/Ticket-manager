using System;
using Microsoft.EntityFrameworkCore;
using Ticket_managment.Models;
namespace Ticket_managment.Data;

public class AppDbContext : DbContext
{
    public DbSet<Ticket> Ticket { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}
}
