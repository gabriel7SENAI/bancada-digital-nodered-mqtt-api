using BancadaDigitalAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BancadaDigitalAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<RegistroBancada> Historico { get; set; }
}
