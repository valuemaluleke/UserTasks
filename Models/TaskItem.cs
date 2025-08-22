using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UsersTasksApi.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [ForeignKey(nameof(Assignee))]
        public int? AssigneeId { get; set; }
        public User? Assignee { get; set; }

        public DateTime? DueDate { get; set; }
    }
}
