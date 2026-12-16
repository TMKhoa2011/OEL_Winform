using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models.Data;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class ResultRepository
    {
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
                .ToDictionary(e => e.Id, e => e.Title);

            var userDict = db.Users
                .AsNoTracking()
                .ToDictionary(u => u.Id.ToString(), u => u.Fullname);

            return rawList.Select(r => new StudentResultDTO
            {
                Id = r.Id,
                Studentid = r.Studentid,
                StudentName = userDict.ContainsKey(r.Studentid) ? userDict[r.Studentid] : r.Studentid,
                Examid = r.Examid,
                ExamTitle = examDict.ContainsKey(r.Examid) ? examDict[r.Examid] : $"Exam #{r.Examid}",
                Score = r.Score,
                Totalcorrect = r.Totalcorrect,
                Timespentseconds = r.Timespentseconds,
                Submittedat = r.Submittedat
            }).ToList();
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
