using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentPlanner.Models;

namespace StudentPlanner.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{


    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Assignment> Assignments => Set<Assignment>();

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    public DbSet<EventItem> Events => Set<EventItem>();

    public DbSet<Note> Notes => Set<Note>();




}
