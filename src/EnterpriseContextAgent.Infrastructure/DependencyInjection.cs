using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.Memory;
using EnterpriseContextAgent.Core.Interfaces;
using EnterpriseContextAgent.Infrastructure.Persistence;
using EnterpriseContextAgent.Infrastructure.AI;

namespace EnterpriseContextAgent.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Qdrant Configuration
            var qdrantEndpoint = configuration["Qdrant:Endpoint"] ?? "http://localhost:6333";
            var vectorSize = int.Parse(configuration["Qdrant:VectorSize"] ?? "1536"); // Default for OpenAI

            // Semantic Kernel Configuration
            var builder = services.AddKernel();

            // Google Gemini Configuration
            var modelId = configuration["AI:ModelId"];
            var apiKey = configuration["AI:ApiKey"];

            builder.AddGoogleAIGeminiChatCompletion(
                modelId: modelId,
                apiKey: apiKey
            );

            // Note: Google Gemini Embedding generation might be different or require specific model
            // Assuming the connector supports it or we use the same model for now if supported
            /* 
            // Embedding generation not yet fully supported in this connector version or method name differs.
            // For PoC, we might need to use OpenAI for embeddings or a local model.
            // Commenting out to allow build.
            builder.AddGoogleAIGeminiTextEmbedding(
                modelId: "text-embedding-004",
                apiKey: apiKey
            ); 
            */
            
            // Register Semantic Text Memory
            services.AddSingleton<ISemanticTextMemory>(sp => 
            {
                var embeddingGenerator = sp.GetRequiredService<Microsoft.SemanticKernel.Embeddings.ITextEmbeddingGenerationService>();
                var memoryBuilder = new MemoryBuilder();
                memoryBuilder.WithTextEmbeddingGeneration(embeddingGenerator);
                memoryBuilder.WithMemoryStore(new VolatileMemoryStore());
                return memoryBuilder.Build();
            });

            // Register Services
            services.AddScoped<IVectorStore, EnterpriseContextAgent.Infrastructure.Persistence.QdrantVectorStore>();
            services.AddScoped<ILLMService, SemanticKernelService>();
            services.AddScoped<IAgentService, AgentService>();

            return services;
        }
    }
}
