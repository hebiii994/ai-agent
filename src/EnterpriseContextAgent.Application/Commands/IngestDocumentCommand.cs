using System;
using System.Threading;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Entities;
using EnterpriseContextAgent.Core.Interfaces;
using MediatR;

namespace EnterpriseContextAgent.Application.Commands
{
    public class IngestDocumentCommand : IRequest<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
    }

    public class IngestDocumentHandler : IRequestHandler<IngestDocumentCommand, Guid>
    {
        private readonly IVectorStore _vectorStore;

        public IngestDocumentHandler(IVectorStore vectorStore)
        {
            _vectorStore = vectorStore;
        }

        public async Task<Guid> Handle(IngestDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = new Document
            {
                Title = request.Title,
                Content = request.Content,
                Source = request.Source
            };

            await _vectorStore.SaveDocumentAsync(document);

            return document.Id;
        }
    }
}
