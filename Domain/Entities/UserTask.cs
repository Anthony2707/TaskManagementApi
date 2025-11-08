using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class UserTask
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public User User { get; set; }

        [Required]
        public int TaskId { get; set; }

        [Required]
        public TaskItem Task { get; set; }
    }
}
