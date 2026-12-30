namespace TaskManagerApi.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}