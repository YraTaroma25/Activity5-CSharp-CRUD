using Microsoft.EntityFrameworkCore;
using FrontendAppActivity.Models;

namespace FrontendAppActivity.DATA
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
    }
}