using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.CrossCutting.DTO;

namespace TaskManager.CrossCutting.Interfaces.Services
{
    public interface ITaskService
    {
        Task<TaskTO?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskTO>> GetTasksByUserIdAsync(string userId);
        Task<TaskTO> CreateTaskAsync(CreateTaskRequest request);
        Task<TaskTO?> CompleteTaskAsync(int id);
        Task<bool> DeleteTaskAsync(int id);
    }
}
