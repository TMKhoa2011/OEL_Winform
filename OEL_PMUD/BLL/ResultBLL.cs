using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using System.Collections.Generic;

namespace OEL_PMUD.BLL
{
    public class ResultBLL
    {
        private readonly ResultRepository _resultRepository = new ResultRepository();

        public List<StudentResultDTO> GetAllResults()
        {
            return _resultRepository.GetResults(null);
        }

        public List<StudentResultDTO> GetResultsByStudent(string studentId)
        {
            return _resultRepository.GetResults(studentId);
        }

        public List<StudentResultDTO> GetStudentResults(string? userId, string? email, string? fullName)
        {
            return _resultRepository.GetStudentResultsForUser(userId, email, fullName);
        }

        public ResultRepository.AdminResultDashboardData GetAdminDashboardData()
        {
            return _resultRepository.GetAdminDashboardData();
        }

        public void DeleteResult(int resultId)
        {
            _resultRepository.DeleteResult(resultId);
        }
    }
}
