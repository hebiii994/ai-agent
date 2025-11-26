using System;
using System.Linq;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Interfaces;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.Connectors.OpenAI; // For PromptExecutionSettings if needed

namespace EnterpriseContextAgent.Infrastructure.AI
{
    public class SemanticKernelService : ILLMService
    {
        private readonly Kernel _kernel;
        private readonly IVectorStore _vectorStore;

        public SemanticKernelService(Kernel kernel, IVectorStore vectorStore)
        {
            _kernel = kernel;
            _vectorStore = vectorStore;
        }

        public async Task<string> GenerateTextAsync(string prompt)
        {
            var result = await _kernel.InvokePromptAsync(prompt);
            return result.GetValue<string>() ?? string.Empty;
        }

        public async Task<ReadOnlyMemory<float>> GenerateEmbeddingAsync(string text)
        {
            var embeddingGenerator = _kernel.GetRequiredService<ITextEmbeddingGenerationService>();
            var embeddings = await embeddingGenerator.GenerateEmbeddingsAsync(new[] { text });
            return embeddings[0];
        }

        public async Task<string> ChatWithDocsAsync(string query)
        {
            // 1. Retrieve relevant documents
            var docs = await _vectorStore.SearchAsync(query);
            
            if (docs.Count == 0)
            {
                return "I couldn't find any relevant information in the documents.";
            }

            // 2. Construct Prompt with Context
            var contextText = string.Join("\n\n", docs.Select(d => $"Source: {d.Source}\nContent: {d.Content}"));
            
            var prompt = $@"You are an intelligent assistant. Use the following context to answer the user's question. 
If the answer is not in the context, say you don't know.

Context:
{contextText}

Question: 
{query}

Answer:";

            // 3. Generate Answer
            var result = await _kernel.InvokePromptAsync(prompt);
            return result.GetValue<string>() ?? string.Empty;
        }
    }
}
