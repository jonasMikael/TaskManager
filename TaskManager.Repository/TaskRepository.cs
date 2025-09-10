using Microsoft.EntityFrameworkCore;
using TaskManager.CrossCutting.Data;
using TaskManager.CrossCutting.Interfaces.Repositories;
using TaskManager.CrossCutting.Models;

namespace TaskManager.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            return await _context.Set<TaskItem>().FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<TaskItem>> GetTasksByUserIdAsync(string userId)
        {
            return await _context.Set<TaskItem>()
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.CreationDate)
                .ToListAsync();
        }

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            _context.Set<TaskItem>().Add(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<TaskItem?> UpdateTaskAsync(TaskItem task)
        {
            var existingTask = await _context.Set<TaskItem>().FirstOrDefaultAsync(t => t.Id == task.Id);
            if (existingTask == null)
                return null;

            var updatedTask = new TaskItem(task.Id, task.Title, task.Description, existingTask.CreationDate, task.DueDate, existingTask.UserId, task.IsCompleted);
            
            existingTask.Title = updatedTask.Title;
            existingTask.Description = updatedTask.Description;
            existingTask.DueDate = updatedTask.DueDate;
            existingTask.IsCompleted = updatedTask.IsCompleted;

            await _context.SaveChangesAsync();
            return existingTask;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Set<TaskItem>().FirstOrDefaultAsync(t => t.Id == id);
            if (task == null)
                return false;

            _context.Set<TaskItem>().Remove(task);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
