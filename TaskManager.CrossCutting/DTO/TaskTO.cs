using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.CrossCutting.DTO
{
    public class TaskTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public DateTime DueDate { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public TaskTO()
        {
        }

        public TaskTO(int id, string title, string description, DateTime creationDate, DateTime dueDate, string userId, bool isCompleted)
        {
            Id = id;
            Title = title;
            Description = description;
            CreationDate = creationDate;
            DueDate = dueDate;
            UserId = userId;
            IsCompleted = isCompleted;
        }
    }

    public class CreateTaskRequest
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "DueDate is required")]
        public DateTime DueDate { get; set; }
        
        [Required(ErrorMessage = "UserId is required")]
        [StringLength(100, ErrorMessage = "UserId cannot exceed 100 characters")]
        public string UserId { get; set; } = string.Empty;

        public CreateTaskRequest()
        {
        }

        public CreateTaskRequest(string title, string description, DateTime dueDate, string userId)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            UserId = userId;
        }
    }
}
