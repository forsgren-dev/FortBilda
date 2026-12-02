namespace WebApi.Models.DTO
{
    public class ExamAdminQuestionDTO
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int SortOrder { get; set; }
        public List<ExamAdminAnswerDTO> Answers { get; set; } = new();
 
    }
}
