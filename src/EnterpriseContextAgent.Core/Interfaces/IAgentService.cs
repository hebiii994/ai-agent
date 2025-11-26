using System.Threading.Tasks;

namespace EnterpriseContextAgent.Core.Interfaces
{
    public interface IAgentService
    {
        Task<string> ExecuteGoalAsync(string goal);
    }
}
