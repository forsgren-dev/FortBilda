namespace WebApi.Models.DTO
{
    public class ExamAdminDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PassingPercentage { get; set; }
        public int MaxScore { get; set; }
        public bool IsPublished { get; set; }
        public List<ExamAdminQuestionDTO> Questions { get; set; } = new();
    }
    
}
