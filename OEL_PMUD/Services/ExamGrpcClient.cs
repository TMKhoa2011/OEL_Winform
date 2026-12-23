using Grpc.Net.Client;
using OEL_PMUD.GrpcService;
using System.Threading.Tasks;

namespace OEL_PMUD.Services
{
    public sealed class ExamGrpcClient
    {
        private readonly string _address;

        public ExamGrpcClient(string address = "https://localhost:7027")
        {
            _address = address;
        }

        public async Task<SummaryReply> GetSummaryAsync(string keyword)
        {
            using var channel = GrpcChannel.ForAddress(_address);
            var client = new ExamRemote.ExamRemoteClient(channel);
            return await client.GetSummaryAsync(new SummaryRequest
            {
                Keyword = keyword ?? string.Empty
            });
        }
    }
}
