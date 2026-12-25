using EnterpriseRag.Domain.Entities;

namespace EnterpriseRag.Infrastructure.Services;

public class TextChunkerService
{
    public IEnumerable<DocumentChunk> CreateChunks(string docId, string title, string rawText, int chunkSize = 500, int overlap = 50)
    {
        // چانکینگ ساده متنی براساس کاراکتر/توکن با اورلپ
        var chunks = new List<DocumentChunk>();
        int start = 0;

        while (start < rawText.Length)
        {
            int length = Math.Min(chunkSize, rawText.Length - start);
            string content = rawText.Substring(start, length);

            chunks.Add(new DocumentChunk
            {
                DocumentId = docId,
                DocumentTitle = title,
                Content = content
            });

            start += chunkSize - overlap;
        }

        return chunks;
    }
}
