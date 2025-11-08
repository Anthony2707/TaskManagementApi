using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TaskPriority
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
    }
}
