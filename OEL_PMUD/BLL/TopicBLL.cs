using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using System;
using System.Collections.Generic;

namespace OEL_PMUD.BLL
{
    public class TopicBLL
    {
        private readonly TopicRepository _topicRepository = new TopicRepository();

        public void InitializeSampleData()
        {
            _topicRepository.EnsureSeededTopics();
        }

        public List<TopicDTO> GetTopics(string? keyword = null)
        {
            return _topicRepository.GetAllTopics(keyword);
        }

        public bool IsDuplicateName(string name, int excludeTopicId = 0)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            return _topicRepository.IsTopicNameExists(name, excludeTopicId);
        }

        public int AddTopic(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Topic name cannot be empty.");

            if (_topicRepository.IsTopicNameExists(name))
                throw new InvalidOperationException("Topic name already exists.");

            return _topicRepository.AddTopic(name, description);
        }

        public bool UpdateTopic(int topicId, string newName, string? newDescription)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Topic name cannot be empty.");

            if (_topicRepository.IsTopicNameExists(newName, topicId))
                throw new InvalidOperationException("Topic name already exists.");

            return _topicRepository.UpdateTopic(topicId, newName, newDescription);
        }

        public bool DeleteTopic(int topicId)
        {
            return _topicRepository.DeleteTopic(topicId);
        }
    }
}
