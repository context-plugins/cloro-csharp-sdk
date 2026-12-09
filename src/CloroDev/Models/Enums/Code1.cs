using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Code1>))]
public sealed class Code1 : OpenStringEnum<Code1>
{
    private Code1(string value) : base(value)
    {
    }

    public static readonly Code1 MissingApiKey = new("MISSING_API_KEY");

    public static readonly Code1 InvalidApiKeyFormat = new("INVALID_API_KEY_FORMAT");

    public static readonly Code1 InvalidOrExpiredApiKey = new("INVALID_OR_EXPIRED_API_KEY");

    public TResult Match<TResult>(Func<TResult> onMissingApiKey,
        Func<TResult> onInvalidApiKeyFormat,
        Func<TResult> onInvalidOrExpiredApiKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MissingApiKey => onMissingApiKey(),
            _ when this == InvalidApiKeyFormat => onInvalidApiKeyFormat(),
            _ when this == InvalidOrExpiredApiKey => onInvalidOrExpiredApiKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onMissingApiKey,
        Action onInvalidApiKeyFormat,
        Action onInvalidOrExpiredApiKey,
        Action<string> otherwise)
    {
        if (this == MissingApiKey) onMissingApiKey();
        else if (this == InvalidApiKeyFormat) onInvalidApiKeyFormat();
        else if (this == InvalidOrExpiredApiKey) onInvalidOrExpiredApiKey();
        else otherwise(Value);
    }
}
