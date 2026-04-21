using TodoManager.Models;

namespace TodoManager.Services;

public interface ITaskService
{
    Task<List<TodoTask>> GetAllAsync(string? statusFilter = null, string? sortBy = null, string? searchTerm = null);
    Task<TodoTask?> GetByIdAsync(int id);
    Task CreateAsync(TodoTask task);
    Task UpdateAsync(TodoTask task);
    Task DeleteAsync(int id);
}