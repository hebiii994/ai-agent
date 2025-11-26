using System;
using System.IO;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Planning.Handlebars;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Planning.Handlebars;

namespace EnterpriseContextAgent.Infrastructure.AI
{
    public class AgentService : IAgentService
    {
        private readonly Kernel _kernel;

        public AgentService(Kernel kernel)
        {
            _kernel = kernel;
            
            // Import Plugins
            _kernel.ImportPluginFromObject(new TimePlugin(), "Time");
            _kernel.ImportPluginFromObject(new SimpleFilePlugin(), "File");
            _kernel.ImportPluginFromObject(new MockHttpPlugin(), "Http");
        }

        public async Task<string> ExecuteGoalAsync(string goal)
        {
            // Create Planner
            var planner = new HandlebarsPlanner(new HandlebarsPlannerOptions() { AllowLoops = true });

            // Create Plan
            var plan = await planner.CreatePlanAsync(_kernel, goal);

            // Execute Plan
            var result = await plan.InvokeAsync(_kernel);

            return result;
        }
    }

    public class TimePlugin
    {
        [KernelFunction("GetCurrentTime")]
        [System.ComponentModel.Description("Gets the current date and time.")]
        public string GetCurrentTime()
        {
            return DateTime.Now.ToString();
        }
    }

    public class MockHttpPlugin
    {
        [KernelFunction("GetStatus")]
        [System.ComponentModel.Description("Gets the status of an external system.")]
        public string GetStatus(string systemName)
        {
            return $"System {systemName} is operational. Status: OK.";
        }
    }

    public class SimpleFilePlugin
    {
        [KernelFunction("WriteFile")]
        [System.ComponentModel.Description("Writes text to a file.")]
        public async Task WriteFileAsync(string path, string content)
        {
            await File.WriteAllTextAsync(path, content);
        }

        [KernelFunction("ReadFile")]
        [System.ComponentModel.Description("Reads text from a file.")]
        public async Task<string> ReadFileAsync(string path)
        {
            if (File.Exists(path))
            {
                return await File.ReadAllTextAsync(path);
            }
            return "File not found.";
        }
    }
}
