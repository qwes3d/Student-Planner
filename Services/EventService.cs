using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public class EventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EventItem>> GetAllAsync(string userId)
    {
        return await _context.Events
            .Where(e => e.UserId == userId)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task AddAsync(EventItem e, string userId)
    {
        e.UserId = userId;

        _context.Events.Add(e);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(EventItem e, string userId)
    {
        var existing = await _context.Events
            .FirstOrDefaultAsync(x =>
                x.Id == e.Id &&
                x.UserId == userId);

        if (existing == null)
            return;

        existing.Title = e.Title;
        existing.Location = e.Location;
        existing.EventDate = e.EventDate;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var existing = await _context.Events
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                x.UserId == userId);

        if (existing == null)
            return;

        _context.Events.Remove(existing);

        await _context.SaveChangesAsync();
    }
}