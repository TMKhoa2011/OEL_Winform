using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class QuizRepository
    {
        public List<QuizSelectionItemDTO> GetQuizSelectionItems()
        {
            using var db = new Appdbcontext();
            var result = new List<QuizSelectionItemDTO>();

            var exams = db.Exams
                .AsNoTracking()
                .OrderByDescending(e => e.Id)
                .Select(e => new QuizSelectionItemDTO
                {
                    Kind = QuizSelectionKind.Exam,
                    Id = e.Id,
                    Title = e.Title,
                    DurationMinutes = e.Durationminutes > 0 ? e.Durationminutes : 60
                })
                .ToList();

            var topics = db.Topics
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .Select(t => new QuizSelectionItemDTO
                {
                    Kind = QuizSelectionKind.Topic,
                    Id = t.Id,
                    Title = t.Name,
                    DurationMinutes = 60
                })
                .ToList();

            result.AddRange(exams);
            result.AddRange(topics);
            return result;
        }

        public List<ExamOptionDTO> GetExamOptions()
        {
            using var db = new Appdbcontext();
            return db.Exams
                .AsNoTracking()
                .OrderByDescending(e => e.Id)
                .Select(e => new ExamOptionDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Durationminutes = e.Durationminutes > 0 ? e.Durationminutes : 60
                })
                .ToList();
        }

        public List<TopicOptionDTO> GetTopics()
        {
            using var db = new Appdbcontext();
            return db.Topics
                .AsNoTracking()
                .OrderBy(t => t.Id)
                .Select(t => new TopicOptionDTO
                {
                    TopicId = t.Id,
                    Name = t.Name
                })
                .ToList();
        }

        public int GetDefaultExamId()
        {
            using var db = new Appdbcontext();
            return db.Exams.AsNoTracking().FirstOrDefault()?.Id ?? 1;
        }

        public List<Question> GetQuestionsByExamId(int examId)
        {
            using var db = new Appdbcontext();
            var linkedIds = db.ExamQuestions
                .AsNoTracking()
                .Where(eq => eq.Examid == examId)
                .OrderBy(eq => eq.Questionorder)
                .ThenBy(eq => eq.Questionid)
                .Select(eq => eq.Questionid)
                .ToList();

            if (linkedIds.Count == 0)
            {
                return new List<Question>();
            }

            var dictQuestions = db.Questions
                .AsNoTracking()
                .Where(q => linkedIds.Contains(q.Id))
                .Include(q => q.Options)
                .ToDictionary(q => q.Id);

            return linkedIds
                .Where(id => dictQuestions.ContainsKey(id))
                .Select(id => dictQuestions[id])
                .ToList();
        }

        public List<Question> GetQuestionsByTopicId(int topicId)
        {
            using var db = new Appdbcontext();
            return db.Questions
                .AsNoTracking()
                .Where(q => q.Topicid == topicId)
                .Include(q => q.Options)
                .ToList();
        }

        public List<Option> GetCorrectOptions(int questionId)
        {
            using var db = new Appdbcontext();
            return db.Options
                .AsNoTracking()
                .Where(o => o.Questionid == questionId && o.Iscorrect == true)
                .ToList();
        }

        public void SaveStudentResult(StudentResult result)
        {
            using var db = new Appdbcontext();
            OelSampleData.EnsureSeededToDatabase(db);
            db.StudentResults.Add(result);
            db.SaveChanges();
        }
    }
}
