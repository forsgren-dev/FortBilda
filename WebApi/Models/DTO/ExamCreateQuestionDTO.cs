namespace WebApi.Models.DTO
{
    public class ExamCreateQuestionDTO
    {
        public string Text { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int SortOrder { get; set; }
        public List<ExamCreateAnswerDTO> Answers { get; set; } = new();
    }
}
