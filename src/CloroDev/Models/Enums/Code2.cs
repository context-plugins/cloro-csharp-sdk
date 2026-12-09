using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Code2>))]
public sealed class Code2 : OpenStringEnum<Code2>
{
    private Code2(string value) : base(value)
    {
    }

    public static readonly Code2 InsufficientCredits = new("INSUFFICIENT_CREDITS");

    public TResult Match<TResult>(Func<TResult> onInsufficientCredits, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InsufficientCredits => onInsufficientCredits(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsufficientCredits, Action<string> otherwise)
    {
        if (this == InsufficientCredits) onInsufficientCredits();
        else otherwise(Value);
    }
}
