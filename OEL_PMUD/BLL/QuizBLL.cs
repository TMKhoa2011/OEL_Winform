using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.BLL
{
    public class QuizBLL
    {
        private readonly QuizRepository _quizRepository = new QuizRepository();

        public List<QuizSelectionItemDTO> GetQuizSelectionItems()
        {
            return _quizRepository.GetQuizSelectionItems();
        }

        public List<ExamOptionDTO> GetExamOptions()
        {
            return _quizRepository.GetExamOptions();
        }

        public List<TopicOptionDTO> GetTopics()
        {
            return _quizRepository.GetTopics();
        }

        public List<Question> LoadQuestionsForExam(int examId)
        {
            return _quizRepository.GetQuestionsByExamId(examId);
        }

        public List<Question> LoadQuestionsForTopic(int topicId, int? limit = null)
        {
            var questions = _quizRepository.GetQuestionsByTopicId(topicId);
            if (questions.Count == 0)
            {
                return questions;
            }

            ShuffleInPlace(questions);

            if (limit.HasValue && limit.Value > 0 && limit.Value < questions.Count)
            {
                questions = questions.Take(limit.Value).ToList();
            }

            foreach (var q in questions)
            {
                if (q.Options != null && q.Options.Count > 1)
                {
                    var shuffledOptions = q.Options.ToList();
                    ShuffleInPlace(shuffledOptions);
                    q.Options = shuffledOptions;
                }
            }

            return questions;
        }

        public QuizResultSummaryDTO GradeAndSaveResult(QuizSubmissionDTO submission)
        {
            int totalScore = 0;
            int maxScore = submission.Questions.Count;
            int timeSpent = Math.Max(0, submission.TotalExamSeconds - submission.TimeLeftSeconds);

            foreach (var q in submission.Questions)
            {
                if (!submission.StudentAnswers.TryGetValue(q.Id, out string? rawAns) || string.IsNullOrWhiteSpace(rawAns))
                    continue;

                string studentAns = rawAns.Trim().ToLower();
                string qType = q.Questiontype?.Trim().ToLower() ?? "";
                var correctOptions = _quizRepository.GetCorrectOptions(q.Id);

                bool isCorrect = (qType.Contains("fill") || qType.Contains("blank") || qType.Contains("short"))
                    ? correctOptions.Any(opt => studentAns.Contains(opt.Optiontext.Trim().ToLower()))
                    : correctOptions.Any(opt => opt.Optiontext.Trim().ToLower() == studentAns);

                if (isCorrect)
                {
                    totalScore++;
                }
            }

            int targetExamId = submission.ExamId ?? _quizRepository.GetDefaultExamId();

            var record = new StudentResult
            {
                Studentid = string.IsNullOrWhiteSpace(submission.StudentId) ? "GuestStudent" : submission.StudentId,
                Examid = targetExamId,
                Score = totalScore,
                Totalcorrect = totalScore,
                Timespentseconds = timeSpent,
                Submittedat = DateTime.Now
            };

            _quizRepository.SaveStudentResult(record);

            return new QuizResultSummaryDTO
            {
                Score = totalScore,
                MaxScore = maxScore,
                TimeSpentSeconds = timeSpent,
                ExamId = targetExamId
            };
        }

        private static void ShuffleInPlace<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
