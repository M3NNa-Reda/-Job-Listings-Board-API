namespace AspDotNetDemo.Data;

using AspDotNetDemo.Models;
using Microsoft.EntityFrameworkCore;
public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<JobListing> JobListings { get; set; }
}

