namespace WebApi.Models.DTO
{
    public class ExamQuestionDTO
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public List<ExamAnswerDTO> Answers { get; set; } = new();
    }
}