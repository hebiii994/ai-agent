using System.Collections.Generic;
using System.Threading.Tasks;
using EnterpriseContextAgent.Core.Entities;

namespace EnterpriseContextAgent.Core.Interfaces
{
    public interface IVectorStore
    {
        Task SaveDocumentAsync(Document document);
        Task<List<Document>> SearchAsync(string query, int limit = 3);
        Task<List<Document>> SearchByVectorAsync(ReadOnlyMemory<float> vector, int limit = 3);
    }
}
