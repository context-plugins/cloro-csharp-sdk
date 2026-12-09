using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

/// <summary>
/// The AI provider to use for this task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskType>))]
public sealed class TaskType : OpenStringEnum<TaskType>
{
    private TaskType(string value) : base(value)
    {
    }

    public static readonly TaskType Aimode = new("AIMODE");

    public static readonly TaskType BingAimode = new("BING_AIMODE");

    public static readonly TaskType Bing = new("BING");

    public static readonly TaskType Google = new("GOOGLE");

    public static readonly TaskType GoogleNews = new("GOOGLE_NEWS");

    public static readonly TaskType GoogleProduct = new("GOOGLE_PRODUCT");

    public static readonly TaskType Gemini = new("GEMINI");

    public static readonly TaskType Chatgpt = new("CHATGPT");

    public static readonly TaskType MetaAi = new("META_AI");

    public TResult Match<TResult>(Func<TResult> onAimode,
        Func<TResult> onBingAimode,
        Func<TResult> onBing,
        Func<TResult> onGoogle,
        Func<TResult> onGoogleNews,
        Func<TResult> onGoogleProduct,
        Func<TResult> onGemini,
        Func<TResult> onChatgpt,
        Func<TResult> onMetaAi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aimode => onAimode(),
            _ when this == BingAimode => onBingAimode(),
            _ when this == Bing => onBing(),
            _ when this == Google => onGoogle(),
            _ when this == GoogleNews => onGoogleNews(),
            _ when this == GoogleProduct => onGoogleProduct(),
            _ when this == Gemini => onGemini(),
            _ when this == Chatgpt => onChatgpt(),
            _ when this == MetaAi => onMetaAi(),
            _ => otherwise(Value)
        };

    public void Match(Action onAimode,
        Action onBingAimode,
        Action onBing,
        Action onGoogle,
        Action onGoogleNews,
        Action onGoogleProduct,
        Action onGemini,
        Action onChatgpt,
        Action onMetaAi,
        Action<string> otherwise)
    {
        if (this == Aimode) onAimode();
        else if (this == BingAimode) onBingAimode();
        else if (this == Bing) onBing();
        else if (this == Google) onGoogle();
        else if (this == GoogleNews) onGoogleNews();
        else if (this == GoogleProduct) onGoogleProduct();
        else if (this == Gemini) onGemini();
        else if (this == Chatgpt) onChatgpt();
        else if (this == MetaAi) onMetaAi();
        else otherwise(Value);
    }
}
