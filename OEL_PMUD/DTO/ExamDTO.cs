namespace OEL_PMUD.DTO
{
    public class ExamDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Durationminutes { get; set; }
        public int Totalquestions { get; set; }
        public int QuestionCount { get; set; }
        public string Createdbyuserid { get; set; } = string.Empty;
    }

    public class TopicOptionDTO
    {
        public int TopicId { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class QuestionCheckDTO
    {
        public int QuestionId { get; set; }
        public string DisplayText { get; set; } = string.Empty;
        public override string ToString() => DisplayText;
    }
}
