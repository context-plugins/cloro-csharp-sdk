using System;
using System.Text.Json.Serialization;
using Cloro.Core.Enum;

namespace Cloro.Models.Enums;

/// <summary>
/// Error code identifying the failure reason.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeError>))]
public sealed class CodeError : OpenStringEnum<CodeError>
{
    private CodeError(string value) : base(value)
    {
    }

    public static readonly CodeError ValidationError = new("VALIDATION_ERROR");

    public static readonly CodeError ResourceAlreadyExists = new("RESOURCE_ALREADY_EXISTS");

    public static readonly CodeError InsufficientCredits = new("INSUFFICIENT_CREDITS");

    public TResult Match<TResult>(Func<TResult> onValidationError,
        Func<TResult> onResourceAlreadyExists,
        Func<TResult> onInsufficientCredits,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ValidationError => onValidationError(),
            _ when this == ResourceAlreadyExists => onResourceAlreadyExists(),
            _ when this == InsufficientCredits => onInsufficientCredits(),
            _ => otherwise(Value)
        };

    public void Match(Action onValidationError,
        Action onResourceAlreadyExists,
        Action onInsufficientCredits,
        Action<string> otherwise)
    {
        if (this == ValidationError) onValidationError();
        else if (this == ResourceAlreadyExists) onResourceAlreadyExists();
        else if (this == InsufficientCredits) onInsufficientCredits();
        else otherwise(Value);
    }
}
