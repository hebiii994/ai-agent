using System.Threading;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Interfaces;
using MediatR;

namespace EnterpriseContextAgent.Application.Queries
{
    public class QueryContextQuery : IRequest<string>
    {
        public string Query { get; set; } = string.Empty;
    }

    public class QueryContextHandler : IRequestHandler<QueryContextQuery, string>
    {
        private readonly ILLMService _llmService;

        public QueryContextHandler(ILLMService llmService)
        {
            _llmService = llmService;
        }

        public async Task<string> Handle(QueryContextQuery request, CancellationToken cancellationToken)
        {
            return await _llmService.ChatWithDocsAsync(request.Query);
        }
    }
}
