using EnterpriseContextAgent.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseContextAgent.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AgentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Executes an agent task based on a natural language goal.
        /// </summary>
        /// <param name="command">The agent task command.</param>
        /// <returns>The result of the task execution.</returns>
        [HttpPost("execute")]
        public async Task<IActionResult> Execute([FromBody] ExecuteAgentTaskCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(new { Result = result });
        }
    }
}
