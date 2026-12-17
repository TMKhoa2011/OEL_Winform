using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class ResultRepository
    {
        public class AdminResultDashboardData
        {
            public List<ExamSummaryDTO> Exams { get; set; } = new();
            public List<StudentSummaryDTO> Students { get; set; } = new();
            public List<StudentResultDTO> Results { get; set; } = new();
        }

        public class ExamSummaryDTO
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
        }

        public class StudentSummaryDTO
        {
            public string Id { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
        }

        public List<StudentResultDTO> GetResults(string? studentId = null)
        {
            using var db = new Appdbcontext();

            var results = db.StudentResults
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(studentId))
            {
                results = results.Where(r => r.Studentid == studentId);
            }

            var rawList = results
                .OrderByDescending(r => r.Submittedat)
                .ThenByDescending(r => r.Id)
                .ToList();

            var examDict = db.Exams
                .AsNoTracking()
                .ToDictionary(e => e.Id, e => e.Title ?? $"Exam #{e.Id}");

            var userDict = db.Users
                .AsNoTracking()
                .ToDictionary(u => u.Id.ToString(), u => u.Fullname ?? string.Empty);

            return rawList.Select(r => new StudentResultDTO
            {
                Id = r.Id,
                Studentid = r.Studentid ?? string.Empty,
                StudentName = (!string.IsNullOrEmpty(r.Studentid) && userDict.ContainsKey(r.Studentid))
                    ? userDict[r.Studentid]
                    : (r.Studentid ?? string.Empty),
                Examid = r.Examid,
                ExamTitle = examDict.ContainsKey(r.Examid) ? examDict[r.Examid] : $"Exam #{r.Examid}",
                Score = r.Score,
                Totalcorrect = r.Totalcorrect,
                Timespentseconds = r.Timespentseconds,
                Submittedat = r.Submittedat
            }).ToList();
        }

        public List<StudentResultDTO> GetStudentResultsForUser(string? userId, string? email, string? fullName)
        {
            using var db = new Appdbcontext();
            OelSampleData.EnsureSeededToDatabase(db);

            string cleanId = (userId ?? string.Empty).Trim();
            string cleanEmail = (email ?? string.Empty).Trim();
            string cleanFullName = (fullName ?? string.Empty).Trim();

            var matchedStudentIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(cleanId))
            {
                matchedStudentIds.Add(cleanId);
            }

            var matchedUsers = db.Users
                .AsNoTracking()
                .Where(u =>
                    (!string.IsNullOrWhiteSpace(cleanId) && u.Id == cleanId) ||
                    (!string.IsNullOrWhiteSpace(cleanEmail) && u.Email == cleanEmail) ||
                    (!string.IsNullOrWhiteSpace(cleanFullName) && u.Fullname == cleanFullName))
                .Select(u => u.Id)
                .ToList();

            foreach (var id in matchedUsers)
            {
                if (!string.IsNullOrWhiteSpace(id))
                {
                    matchedStudentIds.Add(id.Trim());
                }
            }

            var rawList = db.StudentResults
                .AsNoTracking()
                .Where(r => r.Studentid != null && matchedStudentIds.Contains(r.Studentid.Trim()))
                .OrderByDescending(r => r.Submittedat)
                .ThenByDescending(r => r.Id)
                .ToList();

            var examDict = db.Exams
                .AsNoTracking()
                .ToDictionary(e => e.Id, e => e.Title ?? $"Exam #{e.Id}");

            return rawList.Select(r => new StudentResultDTO
            {
                Id = r.Id,
                Studentid = r.Studentid ?? string.Empty,
                StudentName = cleanFullName,
                Examid = r.Examid,
                ExamTitle = examDict.ContainsKey(r.Examid) ? examDict[r.Examid] : $"Exam #{r.Examid}",
                Score = r.Score,
                Totalcorrect = r.Totalcorrect,
                Timespentseconds = r.Timespentseconds,
                Submittedat = r.Submittedat
            }).ToList();
        }

        public AdminResultDashboardData GetAdminDashboardData()
        {
            using var context = new Appdbcontext();
            OelSampleData.EnsureSeededToDatabase(context);

            var exams = context.Exams
                .AsNoTracking()
                .Select(e => new ExamSummaryDTO
                {
                    Id = e.Id,
                    Title = e.Title ?? string.Empty
                })
                .OrderBy(e => e.Id)
                .ToList();

            if (exams.Count == 0)
            {
                exams.Add(new ExamSummaryDTO { Id = 1, Title = "Đề kiểm tra cuối kỳ - OEL_PMUD" });
            }

            var dbStudents = context.Users
                .AsNoTracking()
                .Where(u => u.Role == "Student" && u.Id != "GuestStudent")
                .Select(u => new StudentSummaryDTO
                {
                    Id = u.Id,
                    FullName = u.Fullname ?? string.Empty,
                    Email = u.Email ?? string.Empty
                })
                .OrderBy(u => u.Id)
                .ToList();

            var studentMap = new Dictionary<string, StudentSummaryDTO>(StringComparer.OrdinalIgnoreCase);
            foreach (var s in OelSampleData.Get20Students())
            {
                studentMap[s.Id] = new StudentSummaryDTO
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email
                };
            }

            foreach (var u in dbStudents)
            {
                studentMap[u.Id] = u;
            }

            var students = studentMap.Values
                .OrderBy(u => u.Id)
                .ToList();

            var examMap = exams.ToDictionary(x => x.Id, x => x.Title);

            var results = context.StudentResults
                .AsNoTracking()
                .Where(r => r.Studentid != "GuestStudent")
                .ToList()
                .Select(r =>
                {
                    string sid = r.Studentid ?? string.Empty;
                    studentMap.TryGetValue(sid, out var stu);
                    examMap.TryGetValue(r.Examid, out var examName);

                    return new StudentResultDTO
                    {
                        Id = r.Id,
                        Studentid = sid,
                        StudentName = stu != null ? stu.FullName : sid,
                        Examid = r.Examid,
                        ExamTitle = !string.IsNullOrWhiteSpace(examName) ? examName : $"Đề #{r.Examid}",
                        Score = r.Score,
                        Totalcorrect = r.Totalcorrect,
                        Timespentseconds = r.Timespentseconds,
                        Submittedat = r.Submittedat
                    };
                })
                .OrderByDescending(x => x.Submittedat)
                .ToList();

            return new AdminResultDashboardData
            {
                Exams = exams,
                Students = students,
                Results = results
            };
        }

        public void DeleteResult(int resultId)
        {
            using var db = new Appdbcontext();
            var item = db.StudentResults.FirstOrDefault(r => r.Id == resultId);
            if (item == null) return;

            db.StudentResults.Remove(item);
            db.SaveChanges();
        }
    }
}
