using System.Threading.Tasks;

namespace EnterpriseContextAgent.Core.Interfaces
{
    public interface ILLMService
    {
        Task<string> GenerateTextAsync(string prompt);
        Task<ReadOnlyMemory<float>> GenerateEmbeddingAsync(string text);
        Task<string> ChatWithDocsAsync(string query);
    }
}
