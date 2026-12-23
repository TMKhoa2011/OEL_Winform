using Grpc.Core;
using System.Threading.Tasks;

namespace OEL_PMUD.GrpcService.Services
{
    public class ExamRemoteService : ExamRemote.ExamRemoteBase
    {
        public override Task<SummaryReply> GetSummary(SummaryRequest request, ServerCallContext context)
        {
            var keyword = string.IsNullOrWhiteSpace(request.Keyword) ? "all" : request.Keyword.Trim();
            return Task.FromResult(new SummaryReply
            {
                Message = $"gRPC connected for '{keyword}'",
                TotalRecords = 2
            });
        }
    }
}
