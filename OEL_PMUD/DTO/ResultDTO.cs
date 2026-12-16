using System;

namespace OEL_PMUD.DTO
{
    public class StudentResultDTO
    {
        public int Id { get; set; }
        public string Studentid { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public int Examid { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public double Score { get; set; }
        public int Totalcorrect { get; set; }
        public int Timespentseconds { get; set; }
        public DateTime Submittedat { get; set; }
    }
}
