using System.Collections.Generic;

namespace OEL_PMUD.DTO
{
    public class OptionDTO
    {
        public int Id { get; set; }
        public int Questionid { get; set; }
        public string Optiontext { get; set; } = string.Empty;
        public bool Iscorrect { get; set; }
    }

    public class QuestionDTO
    {
        public int Id { get; set; }
        public int Topicid { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Questiontype { get; set; } = string.Empty;
        public List<OptionDTO> Options { get; set; } = new List<OptionDTO>();
    }
}
