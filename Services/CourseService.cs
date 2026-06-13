using Microsoft.EntityFrameworkCore;
using StudentPlanner.Data;
using StudentPlanner.Models;

namespace StudentPlanner.Services;

public class CourseService
{
    private readonly ApplicationDbContext _context;

    public CourseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Course>> GetCoursesAsync(string userId)
    {
        return await _context.Courses
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    public async Task AddCourseAsync(Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
    }

   public async Task UpdateCourseAsync(Course course)
{
    var existingCourse = await _context.Courses.FindAsync(course.Id);

    if (existingCourse != null)
    {
        existingCourse.Name = course.Name;
        existingCourse.Instructor = course.Instructor;
        existingCourse.Description = course.Description;
        existingCourse.Schedule = course.Schedule;
        existingCourse.Color = course.Color;

        await _context.SaveChangesAsync();
    }
}

    public async Task DeleteCourseAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course != null)
        {
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
        }
    }
}