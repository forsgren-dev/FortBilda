namespace WebApi.Models.DTO
{
    public class CreateExamDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PassingPercentage { get; set; }
        public int MaxScore { get; set; }
        public List<ExamCreateQuestionDTO> Questions { get; set; } = new();

    }
}
