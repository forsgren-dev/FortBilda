namespace WebApi.DbModels
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; } = default;
        public string? LastName { get; set; } = default;
        public string? Email { get; set; } = default;
        public string? PasswordHash { get; set; } = default;
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Nav Props
        public ICollection<ExamAssignment>? ExamAssignments { get; set; } = [];
    }
}