using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;
using Microsoft.SemanticKernel.ChatCompletion;
using Polly;
using Polly.Extensions.Http;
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

            // Configure Polly Policy
            var retryPolicy = Polly.Extensions.Http.HttpPolicyExtensions
                .HandleTransientHttpError()
                .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

            services.AddHttpClient("GeminiClient")
                .AddPolicyHandler(retryPolicy);

            // Register Chat Completion Service manually to use the HttpClient
            builder.Services.AddSingleton<IChatCompletionService>(sp =>
            {
                var httpClient = sp.GetRequiredService<IHttpClientFactory>().CreateClient("GeminiClient");
                return new GoogleAIGeminiChatCompletionService(
                    modelId: modelId,
                    apiKey: apiKey,
                    apiVersion: GoogleAIVersion.V1_Beta,
                    httpClient: httpClient
                );
            });

            builder.Services.AddSingleton<Microsoft.SemanticKernel.Embeddings.ITextEmbeddingGenerationService>(sp =>
                new EnterpriseContextAgent.Infrastructure.AI.GoogleGeminiEmbeddingService(
                    modelId: "embedding-001",
                    apiKey: apiKey,
                    httpClient: sp.GetRequiredService<IHttpClientFactory>().CreateClient("GeminiClient")
                ));
            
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
