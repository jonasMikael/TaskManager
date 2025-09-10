using TaskManager.CrossCutting.DTO;
using TaskManager.CrossCutting.Interfaces.Repositories;
using TaskManager.CrossCutting.Interfaces.Services;
using TaskManager.CrossCutting.Models;

namespace TaskManager.Service
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskTO?> GetTaskByIdAsync(int id)
        {
            var task = await _taskRepository.GetTaskByIdAsync(id);
            if (task == null)
                return null;

            return MapToTaskTO(task);
        }

        public async Task<IEnumerable<TaskTO>> GetTasksByUserIdAsync(string userId)
        {
            var tasks = await _taskRepository.GetTasksByUserIdAsync(userId);
            return tasks.Select(MapToTaskTO);
        }

        public async Task<TaskTO> CreateTaskAsync(CreateTaskRequest request)
        {
            var task = new TaskItem(request.Title, request.Description, request.DueDate, request.UserId);

            var createdTask = await _taskRepository.CreateTaskAsync(task);
            return MapToTaskTO(createdTask);
        }

        public async Task<TaskTO?> CompleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetTaskByIdAsync(id);
            if (task == null)
                return null;

            task.IsCompleted = true;
            var updatedTask = await _taskRepository.UpdateTaskAsync(task);
            
            return updatedTask != null ? MapToTaskTO(updatedTask) : null;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            return await _taskRepository.DeleteTaskAsync(id);
        }

        private static TaskTO MapToTaskTO(TaskItem task)
        {
            return new TaskTO(task.Id, task.Title, task.Description, task.CreationDate, task.DueDate, task.UserId, task.IsCompleted);
        }
    }
}
