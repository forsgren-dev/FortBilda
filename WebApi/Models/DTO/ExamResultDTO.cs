namespace WebApi.Models.DTO
{
    public class ExamResultDTO
    {
        public int ExamAssignmentId { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public bool IsPassed { get; set; }
    }
}
