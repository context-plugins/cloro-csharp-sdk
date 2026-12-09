using System;
using System.Text.Json.Serialization;
using CloroDev.Core.Enum;

namespace CloroDev.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Code>))]
public sealed class Code : OpenStringEnum<Code>
{
    private Code(string value) : base(value)
    {
    }

    public static readonly Code ResourceAlreadyExists = new("RESOURCE_ALREADY_EXISTS");

    public TResult Match<TResult>(Func<TResult> onResourceAlreadyExists, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceAlreadyExists => onResourceAlreadyExists(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceAlreadyExists, Action<string> otherwise)
    {
        if (this == ResourceAlreadyExists) onResourceAlreadyExists();
        else otherwise(Value);
    }
}
