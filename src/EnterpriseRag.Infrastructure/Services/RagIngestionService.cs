using EnterpriseRag.Domain.Entities;

using Microsoft.SemanticKernel.Embeddings;

namespace EnterpriseRag.Infrastructure.Services;

public class RagIngestionService
{
    private readonly ITextEmbeddingGenerationService _embeddingService;
    // یک حافظه موقت در C# برای نگه داشتن چانک‌ها و بردارها
    public static readonly List<DocumentChunk> MemoryStore = new();

    public RagIngestionService(ITextEmbeddingGenerationService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    public async Task<int> IngestDocumentAsync(string docId, string title, string rawText)
    {
        // ۱. چانکینگ متون (تقسیم به بخش‌های ۳۰۰ کاراکتری با اورلپ ۵۰ کاراکتر)
        var chunks = CreateChunks(docId, title, rawText, chunkSize: 300, overlap: 50);

        foreach (var chunk in chunks)
        {
            // ۲. تولید امبدینگ برای هر چانک با استفاده از nomic-embed-text
            var embedding = await _embeddingService.GenerateEmbeddingAsync(chunk.Content);
            chunk.Embedding = embedding;

            // ۳. ذخیره در حافظه
            MemoryStore.Add(chunk);
        }

        return chunks.Count;
    }

    private List<DocumentChunk> CreateChunks(string docId, string title, string text, int chunkSize, int overlap)
    {
        var list = new List<DocumentChunk>();
        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - start);
            string content = text.Substring(start, length);

            list.Add(new DocumentChunk
            {
                DocumentId = docId,
                DocumentTitle = title,
                Content = content
            });

            start += chunkSize - overlap;
            if (start < 0) break;
        }

        return list;
    }
}
