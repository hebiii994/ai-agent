using EnterpriseContextAgent.Application.Commands;
using EnterpriseContextAgent.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseContextAgent.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DocumentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Ingests a document into the vector database.
        /// </summary>
        /// <param name="command">The document ingestion command.</param>
        /// <returns>The ID of the ingested document.</returns>
        [HttpPost("ingest")]
        public async Task<IActionResult> Ingest([FromBody] IngestDocumentCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { Id = id });
        }

        /// <summary>
        /// Chats with the ingested documents.
        /// </summary>
        /// <param name="query">The chat query.</param>
        /// <returns>The AI response.</returns>
        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] QueryContextQuery query)
        {
            var response = await _mediator.Send(query);
            return Ok(new { Response = response });
        }
    }
}
