using System;
using Microsoft.EntityFrameworkCore;
using Ticked_managment.Models;
namespace Ticked_managment.Data;

public class AppDbContext:DbContext
{
public DbSet<Ticket> Ticket { get; set; }
public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
{
    
}
}
