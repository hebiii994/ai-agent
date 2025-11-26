using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Entities;
using EnterpriseContextAgent.Core.Interfaces;
using Microsoft.SemanticKernel.Memory;

namespace EnterpriseContextAgent.Infrastructure.Persistence
{
    public class QdrantVectorStore : IVectorStore
    {
        private readonly ISemanticTextMemory _memory;
        private const string CollectionName = "technical-docs";

        public QdrantVectorStore(ISemanticTextMemory memory)
        {
            _memory = memory;
        }

        public async Task SaveDocumentAsync(Document document)
        {
            // Save the document content as memory
            // We use the document ID as the key
            await _memory.SaveInformationAsync(
                collection: CollectionName,
                text: document.Content,
                id: document.Id.ToString(),
                description: document.Title,
                additionalMetadata: document.Source
            );
        }

        public async Task<List<Document>> SearchAsync(string query, int limit = 3)
        {
            var results = _memory.SearchAsync(
                collection: CollectionName,
                query: query,
                limit: limit,
                minRelevanceScore: 0.7 // Adjustable
            );

            var documents = new List<Document>();

            await foreach (var result in results)
            {
                documents.Add(new Document
                {
                    Id = Guid.Parse(result.Metadata.Id),
                    Content = result.Metadata.Text,
                    Title = result.Metadata.Description,
                    Source = result.Metadata.AdditionalMetadata,
                    // Embedding is not returned by default search, but we have the content
                });
            }

            return documents;
        }

        public Task<List<Document>> SearchByVectorAsync(ReadOnlyMemory<float> vector, int limit = 3)
        {
            // ISemanticTextMemory doesn't expose SearchByVector directly in the simple interface easily without casting or using specific store methods.
            // For this PoC, we will rely on text search or we would need to access the underlying QdrantMemoryStore.
            // But since the requirement A says "Chat with Docs endpoint that retrieves relevant chunks", text search is usually what is meant (query -> embedding -> vector search).
            // The interface IVectorStore defined SearchByVectorAsync, let's implement it if possible or throw/mock.
            // Actually, for RAG, SearchAsync(query) is what we use.
            // Let's leave this as not implemented or try to implement if we had the vector.
            // For now, let's throw NotImplementedException as the main RAG flow uses SearchAsync with text query.
            throw new NotImplementedException("Search by vector directly is not supported by the current ISemanticTextMemory abstraction wrapper.");
        }
    }
}
