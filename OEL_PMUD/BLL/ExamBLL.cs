using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.BLL
{
    public class ExamBLL
    {
        private readonly ExamRepository _examRepository = new ExamRepository();

        public List<TopicOptionDTO> GetTopicFilters()
        {
            var items = _examRepository.GetTopics();
            items.Insert(0, new TopicOptionDTO { TopicId = 0, Name = "-- All Topics --" });
            return items;
        }

        public List<ExamDTO> GetExams()
        {
            return _examRepository.GetAllExams();
        }

        public Exam? GetExamDetail(int examId)
        {
            return _examRepository.GetExamById(examId);
        }

        public List<QuestionCheckDTO> GetQuestionsForExam(int topicId, int? selectedExamId)
        {
            return _examRepository.GetQuestionsForExam(topicId, selectedExamId);
        }

        public HashSet<int> GetAssignedQuestionIds(int examId)
        {
            return _examRepository.GetAssignedQuestionIds(examId);
        }

        public int CreateExam(string title, int durationMinutes, string? sessionUserId)
        {
            string creatorId = !string.IsNullOrWhiteSpace(sessionUserId)
                ? sessionUserId!
                : _examRepository.ResolveDefaultUserId();

            return _examRepository.AddExam(title.Trim(), durationMinutes, creatorId);
        }

        public void UpdateExam(int examId, string title, int durationMinutes)
        {
            _examRepository.UpdateExam(examId, title.Trim(), durationMinutes);
        }

        public void DeleteExam(int examId)
        {
            _examRepository.DeleteExam(examId);
        }

        public void SaveExamQuestions(int examId, int topicFilterId, IEnumerable<int> visibleQuestionIds, IEnumerable<int> checkedQuestionIds)
        {
            _examRepository.SaveExamQuestions(
                examId,
                topicFilterId,
                visibleQuestionIds.ToHashSet(),
                checkedQuestionIds.ToHashSet()
            );
        }
    }
}
