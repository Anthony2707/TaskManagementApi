using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public int StatusId { get; set; }
        public TaskStatus Status { get; set; }

        [Required]
        public int PriorityId { get; set; }
        public TaskPriority Priority { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public ICollection<UserTask> UserTasks { get; set; }
    }
}
