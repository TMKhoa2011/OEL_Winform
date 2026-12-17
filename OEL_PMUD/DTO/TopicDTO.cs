using System;

namespace OEL_PMUD.DTO
{
    public class TopicDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime Createdat { get; set; }
    }
}
