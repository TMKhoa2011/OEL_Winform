using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace OEL_PMUD.Services
{
    public sealed class ResultApiClient
    {
        private static readonly HttpClient Client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7088/")
        };

        public async Task<string> PingAsync(string name = "Khoa")
        {
            return await Client.GetStringAsync($"api/results/ping?name={Uri.EscapeDataString(name)}");
        }

        public async Task<string> GetStudentResultsJsonAsync(string keyword = "")
        {
            return await Client.GetStringAsync($"api/results/student?keyword={Uri.EscapeDataString(keyword)}");
        }
    }
}
