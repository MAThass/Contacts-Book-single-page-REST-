using Microsoft.EntityFrameworkCore;
using net_pc_interview_backend.Entities;

namespace net_pc_interview_backend.Data;

public class AppDbContext : DbContext
{
    // Initializes the database context with the provided configuration options.
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    // Table storing registered users (used for authentication).
    public DbSet<User> Users => Set<User>();
    
    // Table storing contacts managed by the application.
    public DbSet<Contact> Contacts => Set<Contact>();
}