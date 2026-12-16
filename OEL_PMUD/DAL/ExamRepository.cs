using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class ExamRepository
    {
        public string ResolveDefaultUserId()
        {
            using var db = new Appdbcontext();
            var firstUserId = db.Users
                .AsNoTracking()
                .OrderBy(u => u.Id)
                .Select(u => u.Id.ToString())
                .FirstOrDefault();

            return !string.IsNullOrWhiteSpace(firstUserId) ? firstUserId : "admin";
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

        public List<ExamDTO> GetAllExams()
        {
            using var db = new Appdbcontext();
            return db.Exams
                .AsNoTracking()
                .OrderByDescending(e => e.Id)
                .Select(e => new ExamDTO
                {
                    Id = e.Id,
                    Title = e.Title,
                    Durationminutes = e.Durationminutes,
                    Totalquestions = e.Totalquestions,
                    Createdbyuserid = e.Createdbyuserid,
                    QuestionCount = db.ExamQuestions.Count(eq => eq.Examid == e.Id)
                })
                .ToList();
        }

        public Exam? GetExamById(int examId)
        {
            using var db = new Appdbcontext();
            return db.Exams.AsNoTracking().FirstOrDefault(x => x.Id == examId);
        }

        public List<QuestionCheckDTO> GetQuestionsForExam(int topicId, int? selectedExamId)
        {
            using var db = new Appdbcontext();

            var qQuery = db.Questions.AsNoTracking().AsQueryable();
            if (topicId > 0)
            {
                qQuery = qQuery.Where(q => q.Topicid == topicId);
            }

            var questions = qQuery
                .OrderBy(q => q.Id)
                .Select(q => new
                {
                    q.Id,
                    q.Content,
                    q.Questiontype
                })
                .ToList();

            var assignedIds = new HashSet<int>();
            if (selectedExamId.HasValue)
            {
                assignedIds = db.ExamQuestions
                    .AsNoTracking()
                    .Where(eq => eq.Examid == selectedExamId.Value)
                    .Select(eq => eq.Questionid)
                    .ToHashSet();
            }

            var result = new List<QuestionCheckDTO>();
            foreach (var q in questions)
            {
                string shortContent = q.Content.Length > 70 ? q.Content[..70] + "..." : q.Content;
                string mark = assignedIds.Contains(q.Id) ? "[✓] " : "";
                result.Add(new QuestionCheckDTO
                {
                    QuestionId = q.Id,
                    DisplayText = $"{mark}#{q.Id} [{q.Questiontype}] {shortContent}"
                });
            }

            return result;
        }

        public HashSet<int> GetAssignedQuestionIds(int examId)
        {
            using var db = new Appdbcontext();
            return db.ExamQuestions
                .AsNoTracking()
                .Where(eq => eq.Examid == examId)
                .Select(eq => eq.Questionid)
                .ToHashSet();
        }

        public int AddExam(string title, int durationMinutes, string createdByUserId)
        {
            using var db = new Appdbcontext();
            var exam = new Exam
            {
                Title = title,
                Durationminutes = durationMinutes,
                Totalquestions = 0,
                Createdat = DateTime.Now,
                Createdbyuserid = createdByUserId
            };

            db.Exams.Add(exam);
            db.SaveChanges();
            return exam.Id;
        }

        public void UpdateExam(int examId, string title, int durationMinutes)
        {
            using var db = new Appdbcontext();
            var exam = db.Exams.FirstOrDefault(x => x.Id == examId);
            if (exam == null) return;

            exam.Title = title;
            exam.Durationminutes = durationMinutes;
            db.SaveChanges();
        }

        public void DeleteExam(int examId)
        {
            using var db = new Appdbcontext();
            var links = db.ExamQuestions.Where(eq => eq.Examid == examId).ToList();
            db.ExamQuestions.RemoveRange(links);

            var exam = db.Exams.FirstOrDefault(x => x.Id == examId);
            if (exam != null)
            {
                db.Exams.Remove(exam);
            }

            db.SaveChanges();
        }

        public void SaveExamQuestions(int examId, int topicFilterId, HashSet<int> visibleQuestionIds, HashSet<int> checkedQuestionIds)
        {
            using var db = new Appdbcontext();
            var existingLinks = db.ExamQuestions
                .Where(eq => eq.Examid == examId)
                .ToList();

            if (topicFilterId > 0)
            {
                var toRemove = existingLinks
                    .Where(eq => visibleQuestionIds.Contains(eq.Questionid) && !checkedQuestionIds.Contains(eq.Questionid))
                    .ToList();
                db.ExamQuestions.RemoveRange(toRemove);

                var existingSet = existingLinks.Select(eq => eq.Questionid).ToHashSet();
                int nextOrder = existingLinks.Count > 0 ? existingLinks.Max(eq => eq.Questionorder) + 1 : 1;

                foreach (var qId in checkedQuestionIds)
                {
                    if (!existingSet.Contains(qId))
                    {
                        db.ExamQuestions.Add(new ExamQuestion
                        {
                            Examid = examId,
                            Questionid = qId,
                            Questionorder = nextOrder++
                        });
                    }
                }

                db.SaveChanges();

                int finalCount = db.ExamQuestions.Count(eq => eq.Examid == examId);
                var exam = db.Exams.FirstOrDefault(x => x.Id == examId);
                if (exam != null)
                {
                    exam.Totalquestions = finalCount;
                    db.SaveChanges();
                }
            }
            else
            {
                db.ExamQuestions.RemoveRange(existingLinks);
                int order = 1;
                foreach (var qId in checkedQuestionIds)
                {
                    db.ExamQuestions.Add(new ExamQuestion
                    {
                        Examid = examId,
                        Questionid = qId,
                        Questionorder = order++
                    });
                }

                var exam = db.Exams.FirstOrDefault(x => x.Id == examId);
                if (exam != null)
                {
                    exam.Totalquestions = checkedQuestionIds.Count;
                }

                db.SaveChanges();
            }
        }
    }
}
