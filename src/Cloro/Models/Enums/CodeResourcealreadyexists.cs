using System;
using System.Text.Json.Serialization;
using Cloro.Core.Enum;

namespace Cloro.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CodeResourcealreadyexists>))]
public sealed class CodeResourcealreadyexists : OpenStringEnum<CodeResourcealreadyexists>
{
    private CodeResourcealreadyexists(string value) : base(value)
    {
    }

    public static readonly CodeResourcealreadyexists ResourceAlreadyExists = new("RESOURCE_ALREADY_EXISTS");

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
