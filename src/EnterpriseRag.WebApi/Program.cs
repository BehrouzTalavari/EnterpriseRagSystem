using EnterpriseRag.Infrastructure.Plugins;
using EnterpriseRag.Infrastructure.Services;

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;

var builder = WebApplication.CreateBuilder(args);

// خواندن تنظیمات دقیق Ollama از appsettings.json
var ollamaEndpoint = new Uri(builder.Configuration["Ollama:Endpoint"] ?? "http://localhost:11434");
var chatModelId = builder.Configuration["Ollama:ModelId"] ?? "qwen2.5-coder:7b";
var embeddingModelId = builder.Configuration["Ollama:EmbeddingModelId"] ?? "nomic-embed-text";

builder.Services.AddSingleton<RagIngestionService>(sp =>
{
    var kernel = sp.GetRequiredService<Kernel>();
    var embeddingService = kernel.GetRequiredService<ITextEmbeddingGenerationService>();
    return new RagIngestionService(embeddingService);
});



// ۱. ساخت و تنظیم Semantic Kernel
builder.Services.AddTransient<Kernel>(sp =>
{
    var kernelBuilder = Kernel.CreateBuilder();

#pragma warning disable SKEXP0070 // هشدار نسخه پیش‌نمایش اتصال اولاما
    // ثبت مدل چت qwen2.5-coder:7b
    kernelBuilder.AddOllamaChatCompletion(
        modelId: chatModelId,
        endpoint: ollamaEndpoint
    );

    // ثبت مدل امبدینگ nomic-embed-text
    kernelBuilder.AddOllamaTextEmbeddingGeneration(
        modelId: embeddingModelId,
        endpoint: ollamaEndpoint
    );
#pragma warning restore SKEXP0070

    // ثبت پلاگین‌های C#
    kernelBuilder.Plugins.AddFromType<EnterpriseSearchPlugin>("SearchPlugin");

    return kernelBuilder.Build();
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// ۲. اندپوینت تست اولیه چت
app.MapPost("/api/rag/chat", async (string userQuery, Kernel kernel) =>
{
    var chatHistory = new ChatHistory();
    chatHistory.AddSystemMessage("تو یک دستیار ارشد هوش مصنوعی و متخصص C# هستی. پاسخ را روان و دقیق بده.");
    chatHistory.AddUserMessage(userQuery);

    var chatCompletion = kernel.GetRequiredService<IChatCompletionService>();

    var result = await chatCompletion.GetChatMessageContentAsync(chatHistory, kernel: kernel);
    return Results.Ok(new { Response = result.Content });
});


// اندپوینت جدید ۱: بارگذاری اسناد سازمانی در سیستم RAG
app.MapPost("/api/rag/ingest", async (string title, string text, RagIngestionService ingestionService) =>
{
    var docId = Guid.NewGuid().ToString("N")[..8];
    int chunkCount = await ingestionService.IngestDocumentAsync(docId, title, text);

    return Results.Ok(new
    {
        Message = "سند با موفقیت پردازش و بردارسازی شد.",
        DocumentId = docId,
        TotalChunksProcessed = chunkCount
    });
});


app.Run();
