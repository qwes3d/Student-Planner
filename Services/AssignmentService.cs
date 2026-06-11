using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public class AssignmentService
{
    private readonly ApplicationDbContext _context;

    public AssignmentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Assignment>> GetAssignmentsAsync(string userId)
    {
        return await _context.Assignments
            .Where(a => a.UserId == userId)
            .ToListAsync();
    }

    public async Task AddAssignmentAsync(Assignment assignment)
    {
        _context.Assignments.Add(assignment);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAssignmentAsync(Assignment assignment)
    {
        _context.Assignments.Update(assignment);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAssignmentAsync(int id, string userId)
{
    var item = await _context.Assignments
        .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

    if (item == null) return;

    _context.Assignments.Remove(item);
    await _context.SaveChangesAsync();
}
}