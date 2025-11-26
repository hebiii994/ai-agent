using System.Threading;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Interfaces;
using MediatR;

namespace EnterpriseContextAgent.Application.Commands
{
    public class ExecuteAgentTaskCommand : IRequest<string>
    {
        public string Goal { get; set; } = string.Empty;
    }

    public class ExecuteAgentTaskHandler : IRequestHandler<ExecuteAgentTaskCommand, string>
    {
        private readonly IAgentService _agentService;

        public ExecuteAgentTaskHandler(IAgentService agentService)
        {
            _agentService = agentService;
        }

        public async Task<string> Handle(ExecuteAgentTaskCommand request, CancellationToken cancellationToken)
        {
            return await _agentService.ExecuteGoalAsync(request.Goal);
        }
    }
}
