using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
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

            // Add Azure OpenAI or OpenAI Chat Completion and Embedding Generation
            var deploymentName = configuration["AI:DeploymentName"];
            var endpoint = configuration["AI:Endpoint"];
            var apiKey = configuration["AI:ApiKey"];
            var modelId = configuration["AI:ModelId"]; // For OpenAI

            if (!string.IsNullOrEmpty(endpoint))
            {
                // Azure OpenAI
                builder.AddAzureOpenAIChatCompletion(deploymentName, endpoint, apiKey);
                builder.AddAzureOpenAITextEmbeddingGeneration(deploymentName, endpoint, apiKey);
            }
            else
            {
                // OpenAI
                builder.AddOpenAIChatCompletion(modelId ?? "gpt-4", apiKey);
                builder.AddOpenAITextEmbeddingGeneration(modelId ?? "text-embedding-ada-002", apiKey);
            }
            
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
