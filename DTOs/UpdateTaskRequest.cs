using System.ComponentModel.DataAnnotations;

namespace UsersTasksApi.DTOs
{
    public class UpdateTaskRequest
    {
        [Required]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? Description { get; set; }
        public int? AssigneeId { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
