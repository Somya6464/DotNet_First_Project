using Microsoft.EntityFrameworkCore;

namespace dotNet_first_application.Models;

public class ApiDbContext : DbContext
{
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
    {

    }
    public DbSet<Users> Users { get; set; }
}
