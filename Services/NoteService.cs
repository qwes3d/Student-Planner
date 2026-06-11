using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public class NoteService
{
    private readonly ApplicationDbContext _context;

    public NoteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Note>> GetAllAsync(string userId)
    {
        return await _context.Notes
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Note note, string userId)
    {
        note.UserId = userId;

        _context.Notes.Add(note);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Note note, string userId)
    {
        var existing = await _context.Notes
            .FirstOrDefaultAsync(n =>
                n.Id == note.Id &&
                n.UserId == userId);

        if (existing == null)
            return;

        existing.Title = note.Title;
        existing.Content = note.Content;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id, string userId)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n =>
                n.Id == id &&
                n.UserId == userId);

        if (note == null)
            return;

        _context.Notes.Remove(note);

        await _context.SaveChangesAsync();
    }
}