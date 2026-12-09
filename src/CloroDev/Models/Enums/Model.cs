using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Model>))]
public sealed class Model : OpenStringEnum<Model>
{
    private Model(string value) : base(value)
    {
    }

    public static readonly Model Aimode = new("aimode");

    public static readonly Model Aioverview = new("aioverview");

    public static readonly Model Bing = new("bing");

    public static readonly Model BingAimode = new("bing_aimode");

    public static readonly Model Chatgpt = new("chatgpt");

    public static readonly Model Gemini = new("gemini");

    public static readonly Model Google = new("google");

    public static readonly Model MetaAi = new("meta_ai");

    public TResult Match<TResult>(Func<TResult> onAimode,
        Func<TResult> onAioverview,
        Func<TResult> onBing,
        Func<TResult> onBingAimode,
        Func<TResult> onChatgpt,
        Func<TResult> onGemini,
        Func<TResult> onGoogle,
        Func<TResult> onMetaAi,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aimode => onAimode(),
            _ when this == Aioverview => onAioverview(),
            _ when this == Bing => onBing(),
            _ when this == BingAimode => onBingAimode(),
            _ when this == Chatgpt => onChatgpt(),
            _ when this == Gemini => onGemini(),
            _ when this == Google => onGoogle(),
            _ when this == MetaAi => onMetaAi(),
            _ => otherwise(Value)
        };

    public void Match(Action onAimode,
        Action onAioverview,
        Action onBing,
        Action onBingAimode,
        Action onChatgpt,
        Action onGemini,
        Action onGoogle,
        Action onMetaAi,
        Action<string> otherwise)
    {
        if (this == Aimode) onAimode();
        else if (this == Aioverview) onAioverview();
        else if (this == Bing) onBing();
        else if (this == BingAimode) onBingAimode();
        else if (this == Chatgpt) onChatgpt();
        else if (this == Gemini) onGemini();
        else if (this == Google) onGoogle();
        else if (this == MetaAi) onMetaAi();
        else otherwise(Value);
    }
}
