namespace WebApi.DbModels
{
    public class Exam
    {
        public int Id { get; set; }
        public string? Title { get; set; } = default;

        public string? Description { get; set; } = default;

        public int PassingPercentage { get; set; }
        public bool IsPublished { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Nav Props
        public ICollection<ExamQuestion>? Questions { get; set; } = [];
        public ICollection<ExamAssignment>? Assignments { get; set; } = [];
    }
}