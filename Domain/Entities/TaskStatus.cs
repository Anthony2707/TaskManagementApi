using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class TaskStatus
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<TaskItem> Tasks { get; set; }
    }
}
