using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD
{
    public static class OelSampleData
    {
        public static List<(string Id, string FullName, string Email)> Get20Students()
        {
            return new List<(string Id, string FullName, string Email)>
            {
                ("STU01", "Trần Minh Khoa", "stu01@oel.edu.vn"),
                ("STU02", "Nguyễn Hoàng Nam", "stu02@oel.edu.vn"),
                ("STU03", "Lê Thị Thu Hà", "stu03@oel.edu.vn"),
                ("STU04", "Phạm Gia Huy", "stu04@oel.edu.vn"),
                ("STU05", "Đỗ Ngọc Anh", "stu05@oel.edu.vn"),
                ("STU06", "Võ Minh Tuấn", "stu06@oel.edu.vn"),
                ("STU07", "Bùi Khánh Linh", "stu07@oel.edu.vn"),
                ("STU08", "Phan Quốc Bảo", "stu08@oel.edu.vn"),
                ("STU09", "Đặng Phương Thảo", "stu09@oel.edu.vn"),
                ("STU10", "Hoàng Đức Anh", "stu10@oel.edu.vn"),
                ("STU11", "Ngô Thanh Vy", "stu11@oel.edu.vn"),
                ("STU12", "Dương Hữu Nghĩa", "stu12@oel.edu.vn"),
                ("STU13", "Lý Bảo Trâm", "stu13@oel.edu.vn"),
                ("STU14", "Trịnh Quang Vinh", "stu14@oel.edu.vn"),
                ("STU15", "Mai Hồng Nhung", "stu15@oel.edu.vn"),
                ("STU16", "Vũ Tấn Phát", "stu16@oel.edu.vn"),
                ("STU17", "Đinh Quỳnh Chi", "stu17@oel.edu.vn"),
                ("STU18", "Hồ Trung Kiên", "stu18@oel.edu.vn"),
                ("STU19", "Tạ Phương Nhi", "stu19@oel.edu.vn"),
                ("STU20", "Tô Hữu Phước", "stu20@oel.edu.vn")
            };
        }

        public static void EnsureSeededToDatabase(Appdbcontext db)
        {
            var students = Get20Students();
            var existingUserIds = db.Users
                .Select(u => u.Id)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            bool userChanged = false;
            foreach (var s in students)
            {
                if (!existingUserIds.Contains(s.Id))
                {
                    db.Users.Add(new User
                    {
                        Id = s.Id,
                        Fullname = s.FullName,
                        Email = s.Email,
                        Phone = "0900000000",
                        Passwordhash = "123456",
                        Role = "Student"
                    });
                    userChanged = true;
                }
            }

            if (userChanged)
            {
                db.SaveChanges();
            }

            // Chỉ tạo kết quả mẫu nếu bảng StudentResults chưa có bản ghi nào
            if (!db.StudentResults.Any())
            {
                int examId = db.Exams.FirstOrDefault()?.Id ?? 1;
                double[] sampleScores =
                {
                    9.0, 8.5, 8.0, 7.5, 8.5,
                    6.5, 7.0, 9.5, 5.5, 8.0,
                    7.5, 4.5, 8.5, 7.0, 6.0,
                    8.0, 7.5, 6.5, 8.0, 5.0
                };

                DateTime baseDate = new DateTime(2026, 11, 20, 8, 30, 0);

                for (int i = 0; i < students.Count; i++)
                {
                    double score = sampleScores[i % sampleScores.Length];
                    int correct = (int)Math.Round(score * 2);
                    int sec = 480 + (i * 22);

                    db.StudentResults.Add(new StudentResult
                    {
                        Studentid = students[i].Id,
                        Examid = examId,
                        Score = score,
                        Totalcorrect = correct,
                        Timespentseconds = sec,
                        Submittedat = baseDate.AddHours(i * 4)
                    });
                }

                db.SaveChanges();
            }
        }
    }
}