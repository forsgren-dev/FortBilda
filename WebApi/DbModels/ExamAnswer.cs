namespace WebApi.DbModels
{
    public class ExamAnswer
    {
        public int Id { get; set; }
        public int ExamQuestionId { get; set; }
        public string? AnswerText { get; set; } = default;
        public bool IsCorrect { get; set; } = false;
        public int SortOrder { get; set; } = default;

        // Nav Props
        public ExamResult? ExamResult { get; set; }
        public ExamQuestion? ExamQuestion { get; set; }
    }
}