namespace WebApi.DbModels
{
    public class ExamQuestion
    {
        public int Id { get; set; }
        public int ExamId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? ImagePath { get; set; } = default;
        public int SortOrder { get; set; } = default;

        // Nav Props
        public Exam? Exam { get; set; }
        public ICollection<ExamAnswer>? ExamAnswers { get; set; } = [];
    }
}