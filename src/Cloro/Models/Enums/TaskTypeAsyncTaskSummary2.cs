using System;
using System.Text.Json.Serialization;
using Cloro.Core.Enum;

namespace Cloro.Models.Enums;

/// <summary>
/// The AI provider for this task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskTypeAsyncTaskSummary2>))]
public sealed class TaskTypeAsyncTaskSummary2 : OpenStringEnum<TaskTypeAsyncTaskSummary2>
{
    private TaskTypeAsyncTaskSummary2(string value) : base(value)
    {
    }

    public static readonly TaskTypeAsyncTaskSummary2 Aimode = new("AIMODE");

    public static readonly TaskTypeAsyncTaskSummary2 Google = new("GOOGLE");

    public static readonly TaskTypeAsyncTaskSummary2 GoogleNews = new("GOOGLE_NEWS");

    public static readonly TaskTypeAsyncTaskSummary2 GoogleProduct = new("GOOGLE_PRODUCT");

    public static readonly TaskTypeAsyncTaskSummary2 Gemini = new("GEMINI");

    public static readonly TaskTypeAsyncTaskSummary2 Chatgpt = new("CHATGPT");

    public static readonly TaskTypeAsyncTaskSummary2 Copilot = new("COPILOT");

    public static readonly TaskTypeAsyncTaskSummary2 Perplexity = new("PERPLEXITY");

    public TResult Match<TResult>(Func<TResult> onAimode,
        Func<TResult> onGoogle,
        Func<TResult> onGoogleNews,
        Func<TResult> onGoogleProduct,
        Func<TResult> onGemini,
        Func<TResult> onChatgpt,
        Func<TResult> onCopilot,
        Func<TResult> onPerplexity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aimode => onAimode(),
            _ when this == Google => onGoogle(),
            _ when this == GoogleNews => onGoogleNews(),
            _ when this == GoogleProduct => onGoogleProduct(),
            _ when this == Gemini => onGemini(),
            _ when this == Chatgpt => onChatgpt(),
            _ when this == Copilot => onCopilot(),
            _ when this == Perplexity => onPerplexity(),
            _ => otherwise(Value)
        };

    public void Match(Action onAimode,
        Action onGoogle,
        Action onGoogleNews,
        Action onGoogleProduct,
        Action onGemini,
        Action onChatgpt,
        Action onCopilot,
        Action onPerplexity,
        Action<string> otherwise)
    {
        if (this == Aimode) onAimode();
        else if (this == Google) onGoogle();
        else if (this == GoogleNews) onGoogleNews();
        else if (this == GoogleProduct) onGoogleProduct();
        else if (this == Gemini) onGemini();
        else if (this == Chatgpt) onChatgpt();
        else if (this == Copilot) onCopilot();
        else if (this == Perplexity) onPerplexity();
        else otherwise(Value);
    }
}
