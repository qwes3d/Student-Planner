using StudentPlanner.Data;
using StudentPlanner.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentPlanner.Services;

public class ReminderService
{
    private readonly ApplicationDbContext _context;

    public ReminderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Assignment>> GetUpcomingAssignments(string userId)
    {
        return await _context.Assignments
            .Where(a => a.UserId == userId && !a.Completed)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }
}