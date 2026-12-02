namespace WebApi.Models.DTO
{
    public class ExamDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PassingPercentage { get; set; }
        public int MaxScore { get; set; }
        public List<ExamQuestionDTO> Questions { get; set; } = new();
    }
}
