using System;

namespace EnterpriseContextAgent.Core.Entities
{
    public class Document
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty; // e.g., filename
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        public List<float> Embedding { get; set; } = new List<float>();
    }
}
