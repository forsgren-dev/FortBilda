namespace WebApi.Models.DTO
{
    public class ExamCreateAnswerDTO
    {
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int SortOrder { get; set; }
    }
}
