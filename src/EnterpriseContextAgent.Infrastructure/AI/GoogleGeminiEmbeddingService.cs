using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Embeddings;

namespace EnterpriseContextAgent.Infrastructure.AI
{
    public class GoogleGeminiEmbeddingService : ITextEmbeddingGenerationService
    {
        private readonly string _modelId;
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public IReadOnlyDictionary<string, object?> Attributes => new Dictionary<string, object?>();

        public GoogleGeminiEmbeddingService(string modelId, string apiKey, HttpClient httpClient = null)
        {
            _modelId = modelId;
            _apiKey = apiKey;
            _httpClient = httpClient ?? new HttpClient();
        }

        public async Task<IList<ReadOnlyMemory<float>>> GenerateEmbeddingsAsync(IList<string> data, Kernel? kernel = null, CancellationToken cancellationToken = default)
        {
            var embeddings = new List<ReadOnlyMemory<float>>();

            foreach (var text in data)
            {
                var embedding = await GenerateEmbeddingAsync(text, cancellationToken);
                embeddings.Add(embedding);
            }

            return embeddings;
        }

        private async Task<ReadOnlyMemory<float>> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken)
        {
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_modelId}:embedContent?key={_apiKey}";

            var requestBody = new
            {
                content = new
                {
                    parts = new[]
                    {
                        new { text = text }
                    }
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content, cancellationToken);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
            using var doc = JsonDocument.Parse(responseJson);
            
            // Response format: { "embedding": { "values": [ ... ] } }
            if (doc.RootElement.TryGetProperty("embedding", out var embeddingElement) &&
                embeddingElement.TryGetProperty("values", out var valuesElement))
            {
                var floats = new List<float>();
                foreach (var value in valuesElement.EnumerateArray())
                {
                    floats.Add(value.GetSingle());
                }
                return new ReadOnlyMemory<float>(floats.ToArray());
            }

            throw new Exception("Invalid response format from Google Gemini API");
        }
    }
}
