using OEL_PMUD.Models;
using System.Collections.Generic;

namespace OEL_PMUD.DTO
{
    public enum QuizSelectionKind
    {
        Exam,
        Topic
    }

    public class QuizSelectionItemDTO
    {
        public QuizSelectionKind Kind { get; set; }
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationMinutes { get; set; } = 60;
        public string DisplayText => Kind == QuizSelectionKind.Exam
            ? $"[Exam] {Title} ({DurationMinutes} mins)"
            : $"[Topic] {Title}";
    }

    public class ExamOptionDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Durationminutes { get; set; }
        public string DisplayText => $"{Title} ({Durationminutes} mins)";
    }

    public class QuizSubmissionDTO
    {
        public string StudentId { get; set; } = "GuestStudent";
        public int? ExamId { get; set; }
        public int TotalExamSeconds { get; set; }
        public int TimeLeftSeconds { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();
        public Dictionary<int, string> StudentAnswers { get; set; } = new Dictionary<int, string>();
    }

    public class QuizResultSummaryDTO
    {
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public int TimeSpentSeconds { get; set; }
        public int ExamId { get; set; }
    }
}
