using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class QuestionRepository
    {
        public List<TopicOptionDTO> GetAllTopics()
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

        public List<QuestionDTO> GetAllQuestions(int? topicId = null)
        {
            using var db = new Appdbcontext();

            var query = db.Questions
                .AsNoTracking()
                .Include(q => q.Options)
                .AsQueryable();

            if (topicId.HasValue && topicId.Value > 0)
            {
                query = query.Where(q => q.Topicid == topicId.Value);
            }

            var topicDict = db.Topics
                .AsNoTracking()
                .ToDictionary(t => t.Id, t => t.Name);

            return query
                .OrderByDescending(q => q.Id)
                .Select(q => new QuestionDTO
                {
                    Id = q.Id,
                    Topicid = q.Topicid,
                    TopicName = topicDict.ContainsKey(q.Topicid) ? topicDict[q.Topicid] : string.Empty,
                    Content = q.Content,
                    Questiontype = q.Questiontype,
                    Options = q.Options.Select(o => new OptionDTO
                    {
                        Id = o.Id,
                        Questionid = o.Questionid,
                        Optiontext = o.Optiontext,
                        Iscorrect = o.Iscorrect == true
                    }).ToList()
                })
                .ToList();
        }

        public int AddQuestion(int topicId, string content, string questionType, List<OptionDTO> options)
        {
            using var db = new Appdbcontext();
            var question = new Question
            {
                Topicid = topicId,
                Content = content,
                Questiontype = questionType
            };

            db.Questions.Add(question);
            db.SaveChanges();

            foreach (var opt in options)
            {
                db.Options.Add(new Option
                {
                    Questionid = question.Id,
                    Optiontext = opt.Optiontext,
                    Iscorrect = opt.Iscorrect
                });
            }

            db.SaveChanges();
            return question.Id;
        }

        public void UpdateQuestion(int questionId, int topicId, string content, string questionType, List<OptionDTO> options)
        {
            using var db = new Appdbcontext();
            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) return;

            question.Topicid = topicId;
            question.Content = content;
            question.Questiontype = questionType;

            var oldOptions = db.Options.Where(o => o.Questionid == questionId).ToList();
            db.Options.RemoveRange(oldOptions);

            foreach (var opt in options)
            {
                db.Options.Add(new Option
                {
                    Questionid = questionId,
                    Optiontext = opt.Optiontext,
                    Iscorrect = opt.Iscorrect
                });
            }

            db.SaveChanges();
        }

        public void DeleteQuestion(int questionId)
        {
            using var db = new Appdbcontext();
            var links = db.ExamQuestions.Where(eq => eq.Questionid == questionId).ToList();
            db.ExamQuestions.RemoveRange(links);

            var options = db.Options.Where(o => o.Questionid == questionId).ToList();
            db.Options.RemoveRange(options);

            var question = db.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question != null)
            {
                db.Questions.Remove(question);
            }

            db.SaveChanges();
        }
    }
}
