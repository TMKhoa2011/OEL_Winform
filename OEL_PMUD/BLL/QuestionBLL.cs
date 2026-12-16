using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.BLL
{
    public class QuestionBLL
    {
        private readonly QuestionRepository _questionRepository = new QuestionRepository();

        public List<TopicOptionDTO> GetTopics()
        {
            return _questionRepository.GetAllTopics();
        }

        public List<QuestionDTO> GetQuestions(int? topicId = null)
        {
            return _questionRepository.GetAllQuestions(topicId);
        }

        public int CreateQuestion(int topicId, string content, string questionType, IEnumerable<OptionDTO> options)
        {
            var cleanOptions = options
                .Where(o => !string.IsNullOrWhiteSpace(o.Optiontext))
                .Select(o => new OptionDTO
                {
                    Optiontext = o.Optiontext.Trim(),
                    Iscorrect = o.Iscorrect
                })
                .ToList();

            return _questionRepository.AddQuestion(topicId, content.Trim(), questionType.Trim(), cleanOptions);
        }

        public void UpdateQuestion(int questionId, int topicId, string content, string questionType, IEnumerable<OptionDTO> options)
        {
            var cleanOptions = options
                .Where(o => !string.IsNullOrWhiteSpace(o.Optiontext))
                .Select(o => new OptionDTO
                {
                    Optiontext = o.Optiontext.Trim(),
                    Iscorrect = o.Iscorrect
                })
                .ToList();

            _questionRepository.UpdateQuestion(questionId, topicId, content.Trim(), questionType.Trim(), cleanOptions);
        }

        public void DeleteQuestion(int questionId)
        {
            _questionRepository.DeleteQuestion(questionId);
        }
    }
}
