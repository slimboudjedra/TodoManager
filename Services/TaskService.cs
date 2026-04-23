using Microsoft.EntityFrameworkCore;
using TodoManager.Data;
using TodoManager.Models;
using TaskStatus = TodoManager.Models.TaskStatus;

namespace TodoManager.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TodoTask>> GetAllAsync(string? statusFilter = null, string? sortBy = null, string? searchTerm = null)
    {
        IQueryable<TodoTask> query = _context.TodoTasks;

        if (!string.IsNullOrWhiteSpace(statusFilter) &&
            Enum.TryParse<TaskStatus>(statusFilter, out var parsedStatus))
        {
            query = query.Where(t => t.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(t =>
                t.Title.Contains(searchTerm) ||
                (t.Description != null && t.Description.Contains(searchTerm)));
        }

        query = sortBy switch
        {
            "date_desc" => query.OrderByDescending(t => t.CreatedAt),
            "date_asc" => query.OrderBy(t => t.CreatedAt),
            "priority_desc" => query.OrderByDescending(t => t.Priority),
            "priority_asc" => query.OrderBy(t => t.Priority),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        return await query.ToListAsync();
    }

    public async Task<TodoTask?> GetByIdAsync(int id)
    {
        return await _context.TodoTasks.FindAsync(id);
    }

    public async Task CreateAsync(TodoTask task)
    {
        _context.TodoTasks.Add(task);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TodoTask task)
    {
        _context.TodoTasks.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.TodoTasks.FindAsync(id);
        if (task is null)
            return;

        _context.TodoTasks.Remove(task);
        await _context.SaveChangesAsync();
    }

}