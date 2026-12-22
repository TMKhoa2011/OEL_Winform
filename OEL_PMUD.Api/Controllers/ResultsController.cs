using Microsoft.AspNetCore.Mvc;

namespace OEL_PMUD.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResultsController : ControllerBase
    {
        // Test nhanh xem API có sống không: GET api/results/ping?name=Khoa
        [HttpGet("ping")]
        public ActionResult<string> Ping(string name = "K A Taec")
        {
            return Ok($"Hello {name} from OEL_PMUD SOA API");
        }

        // Endpoint mẫu trả danh sách kết quả dạng JSON
        [HttpGet("student")]
        public IActionResult GetByStudent(string? keyword = null)
        {
            var sample = new[]
            {
                new { Id = 1, Student = "Trần Minh Khoa", Score = 9.0, Keyword = keyword ?? "" },
                new { Id = 2, Student = "Demo Student", Score = 8.5, Keyword = keyword ?? "" }
            };
            return Ok(sample);
        }
    }
}
