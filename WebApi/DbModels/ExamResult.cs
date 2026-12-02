namespace WebApi.DbModels
{
    public class ExamResult
    {
        public int Id { get; set; }
        public int ExamAssignmentId { get; set; }
        public int Score { get; set; } = default;
        public int MaxScore { get; set; } = default;
        public bool IsPassed { get; set; } = false;
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        // Nav Props
        public ExamAssignment? ExamAssignment { get; set; }
        public List<ExamAnswer> SelectedExamAnswers { get; set; } = [];
    }
}