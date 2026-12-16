using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using System.Collections.Generic;

namespace OEL_PMUD.BLL
{
    public class QuestionBLL
    {
        private readonly QuestionRepository _questionRepository = new QuestionRepository();

        public void InitializeSampleData()
        {
            _questionRepository.EnsureSeededData();
        }

        public List<TopicOptionDTO> GetTopics()
        {
            return _questionRepository.GetAllTopics();
        }

        public List<QuestionDTO> GetQuestions(int? topicId = null)
        {
            return _questionRepository.GetAllQuestions(topicId);
        }

        public int CreateQuestion(int topicId, string content, string questionType, int difficulty = 1)
        {
            return _questionRepository.AddQuestion(topicId, content.Trim(), questionType.Trim(), difficulty);
        }

        public void UpdateQuestion(int questionId, int topicId, string content, string questionType, int difficulty = 1)
        {
            _questionRepository.UpdateQuestion(questionId, topicId, content.Trim(), questionType.Trim(), difficulty);
        }

        public void DeleteQuestion(int questionId)
        {
            _questionRepository.DeleteQuestion(questionId);
        }

        public List<OptionDTO> GetOptions(int questionId)
        {
            return _questionRepository.GetOptionsByQuestionId(questionId);
        }

        public int AddOption(int questionId, string optionText, bool isCorrect)
        {
            return _questionRepository.AddOption(questionId, optionText.Trim(), isCorrect);
        }

        public void UpdateOption(int optionId, string optionText, bool isCorrect)
        {
            _questionRepository.UpdateOption(optionId, optionText.Trim(), isCorrect);
        }

        public void DeleteOption(int optionId)
        {
            _questionRepository.DeleteOption(optionId);
        }
    }
}
