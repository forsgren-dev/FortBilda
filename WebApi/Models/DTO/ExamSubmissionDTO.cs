namespace WebApi.Models.DTO
{
    public class ExamSubmissionDTO
    {
        public int ExamAssignmentId { get; set; }
        public List<int> SelectedExamAnswerIds { get; set; } = new();
    }
}