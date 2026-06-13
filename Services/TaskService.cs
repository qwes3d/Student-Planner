using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public class TaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllAsync(string userId)
    {
        return await _context.Tasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(TaskItem task, string userId)
    {
        task.UserId = userId;

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskItem task, string userId)
    {
        var existing = await _context.Tasks
            
            .FirstOrDefaultAsync(x =>
                x.Id == task.Id &&
                x.UserId == userId);

        if (existing == null)
            return;

        existing.Title = task.Title;
        existing.Completed = task.Completed;

        await _context.SaveChangesAsync();
    } 
    

    public async Task DeleteAsync(int id, string userId)
    {
        var existing = await _context.Tasks
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.UserId == userId);

        if (existing == null)
            return;

        _context.Tasks.Remove(existing);

        await _context.SaveChangesAsync();
    }
}