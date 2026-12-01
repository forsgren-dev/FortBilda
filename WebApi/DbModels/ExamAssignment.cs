namespace WebApi.DbModels
{
    public class ExamAssignment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ExamId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? StartedAt { get; set; } = default;

        // Nav Props
        public Exam? Exam { get; set; }
        public User? User { get; set; }
    }
}