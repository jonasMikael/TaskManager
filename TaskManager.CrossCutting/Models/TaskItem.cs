using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.CrossCutting.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string Description { get; set; } = string.Empty;
        
        public DateTime CreationDate { get; set; }
        
        public DateTime DueDate { get; set; }
        
        [Required(ErrorMessage = "UserId is required")]
        [StringLength(100, ErrorMessage = "UserId cannot exceed 100 characters")]
        public string UserId { get; set; } = string.Empty;
        
        public bool IsCompleted { get; set; }

        public TaskItem()
        {
        }

        public TaskItem(string title, string description, DateTime dueDate, string userId)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            UserId = userId;
            CreationDate = DateTime.UtcNow;
            IsCompleted = false;
        }

        public TaskItem(int id, string title, string description, DateTime creationDate, DateTime dueDate, string userId, bool isCompleted)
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
}
