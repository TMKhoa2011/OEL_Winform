using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class TopicRepository
    {
        public void EnsureSeededTopics()
        {
            using var db = new Appdbcontext();
            if (db.Topics.Any()) return;

            var listTopics = new[]
            {
                new Topic { Name = "Travel and Tourism", Description = "Topics about traveling, hotels, and tourism services", Createdat = DateTime.Now },
                new Topic { Name = "Education and School Life", Description = "Topics about studying, school activities, and exams", Createdat = DateTime.Now },
                new Topic { Name = "Workspace and Business", Description = "Topics about office work, business, and corporate communication", Createdat = DateTime.Now },
                new Topic { Name = "Daily Life and Hobbies", Description = "Topics about daily routines, leisure activities, and interests", Createdat = DateTime.Now },
                new Topic { Name = "Technology and Media", Description = "Topics about modern technology, devices, and social media", Createdat = DateTime.Now },
                new Topic { Name = "Health and Fitness", Description = "Topics about physical health, sports, and well-being", Createdat = DateTime.Now },
                new Topic { Name = "Enviroment and Nature", Description = "Topics about nature preservation, climate, and ecology", Createdat = DateTime.Now },
                new Topic { Name = "Grammar and Vocabulary Fundamentals", Description = "Core English grammar rules and essential vocabulary sets", Createdat = DateTime.Now }
            };

            db.Topics.AddRange(listTopics);
            db.SaveChanges();
        }

        public List<TopicDTO> GetAllTopics(string? keyword = null)
        {
            using var db = new Appdbcontext();
            var query = db.Topics.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string key = keyword.Trim().ToLower();
                query = query.Where(t =>
                    t.Name.ToLower().Contains(key) ||
                    (t.Description != null && t.Description.ToLower().Contains(key)));
            }

            return query
                .OrderBy(t => t.Id)
                .Select(t => new TopicDTO
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    Createdat = t.Createdat
                })
                .ToList();
        }

        public bool IsTopicNameExists(string name, int excludeTopicId = 0)
        {
            using var db = new Appdbcontext();
            string cleanName = name.Trim().ToLower();
            return db.Topics.Any(t => t.Name.ToLower() == cleanName && t.Id != excludeTopicId);
        }

        public int AddTopic(string name, string? description)
        {
            using var db = new Appdbcontext();
            var newTopic = new Topic
            {
                Name = name.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                Createdat = DateTime.Now
            };

            db.Topics.Add(newTopic);
            db.SaveChanges();
            return newTopic.Id;
        }

        public bool UpdateTopic(int topicId, string newName, string? newDescription)
        {
            using var db = new Appdbcontext();
            var topic = db.Topics.FirstOrDefault(t => t.Id == topicId);
            if (topic == null) return false;

            topic.Name = newName.Trim();
            topic.Description = string.IsNullOrWhiteSpace(newDescription) ? null : newDescription.Trim();
            db.SaveChanges();
            return true;
        }

        public bool DeleteTopic(int topicId)
        {
            using var db = new Appdbcontext();
            var topic = db.Topics.FirstOrDefault(t => t.Id == topicId);
            if (topic == null) return false;

            db.Topics.Remove(topic);
            db.SaveChanges();
            return true;
        }
    }
}
