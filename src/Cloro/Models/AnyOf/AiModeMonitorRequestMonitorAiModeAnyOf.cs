using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.AnyOf;

[JsonConverter(typeof(AiModeMonitorRequestMonitorAiModeAnyOfConverter))]
public record AiModeMonitorRequestMonitorAiModeAnyOf
{
    private readonly Optional<AiModeMonitorRequest> _aiModeMonitorRequestValue;

    private readonly Optional<AiModeMonitorRequestMonitorAiMode> _aiModeMonitorRequestMonitorAiModeValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private AiModeMonitorRequestMonitorAiModeAnyOf(Optional<AiModeMonitorRequest> aiModeMonitorRequestValue,
        Optional<AiModeMonitorRequestMonitorAiMode> aiModeMonitorRequestMonitorAiModeValue,
        Optional<UnknownArm> unknownValue)
    {
        _aiModeMonitorRequestValue = aiModeMonitorRequestValue;
        _aiModeMonitorRequestMonitorAiModeValue = aiModeMonitorRequestMonitorAiModeValue;
        _unknownValue = unknownValue;
    }

    public static AiModeMonitorRequestMonitorAiModeAnyOf AiModeMonitorRequest(AiModeMonitorRequest value) =>
        new(Optional<AiModeMonitorRequest>.Some(value), default, default);

    public static AiModeMonitorRequestMonitorAiModeAnyOf AiModeMonitorRequestMonitorAiMode(AiModeMonitorRequestMonitorAiMode value) =>
        new(default, Optional<AiModeMonitorRequestMonitorAiMode>.Some(value), default);

    internal static AiModeMonitorRequestMonitorAiModeAnyOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAiModeMonitorRequest([NotNullWhen(true)] out AiModeMonitorRequest? value) =>
        _aiModeMonitorRequestValue.TryGetValue(out value);

    public bool TryGetAiModeMonitorRequestMonitorAiMode([NotNullWhen(true)] out AiModeMonitorRequestMonitorAiMode? value) =>
        _aiModeMonitorRequestMonitorAiModeValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AiModeMonitorRequestMonitorAiModeAnyOf(AiModeMonitorRequest value) =>
        AiModeMonitorRequest(value);

    public static implicit operator AiModeMonitorRequestMonitorAiModeAnyOf(AiModeMonitorRequestMonitorAiMode value) =>
        AiModeMonitorRequestMonitorAiMode(value);

    public TResult Match<TResult>(Func<AiModeMonitorRequest, TResult> onAiModeMonitorRequest,
        Func<AiModeMonitorRequestMonitorAiMode, TResult> onAiModeMonitorRequestMonitorAiMode,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAiModeMonitorRequest(out var aiModeMonitorRequestValue) => onAiModeMonitorRequest(
                aiModeMonitorRequestValue),
            _ when TryGetAiModeMonitorRequestMonitorAiMode(
                out var aiModeMonitorRequestMonitorAiModeValue) => onAiModeMonitorRequestMonitorAiMode(
                aiModeMonitorRequestMonitorAiModeValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(AiModeMonitorRequestMonitorAiModeAnyOf)} holds no value.")
        };

    public void Match(Action<AiModeMonitorRequest> onAiModeMonitorRequest,
        Action<AiModeMonitorRequestMonitorAiMode> onAiModeMonitorRequestMonitorAiMode,
        Action<JsonElement> otherwise)
    {
        if (TryGetAiModeMonitorRequest(out var aiModeMonitorRequestValue)) onAiModeMonitorRequest(
            aiModeMonitorRequestValue);
        else if (TryGetAiModeMonitorRequestMonitorAiMode(
            out var aiModeMonitorRequestMonitorAiModeValue)) onAiModeMonitorRequestMonitorAiMode(
            aiModeMonitorRequestMonitorAiModeValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AiModeMonitorRequestMonitorAiModeAnyOf)} holds no value.");
    }

    public virtual bool Equals(AiModeMonitorRequestMonitorAiModeAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAiModeMonitorRequest(out var value) => other.TryGetAiModeMonitorRequest(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAiModeMonitorRequestMonitorAiMode(
                out var value) => other.TryGetAiModeMonitorRequestMonitorAiMode(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetAiModeMonitorRequest(out var aiModeMonitorRequestValue))
        {
            hash.Add(0);
            hash.AddValue(aiModeMonitorRequestValue);
        }
        else if (TryGetAiModeMonitorRequestMonitorAiMode(out var aiModeMonitorRequestMonitorAiModeValue))
        {
            hash.Add(1);
            hash.AddValue(aiModeMonitorRequestMonitorAiModeValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AiModeMonitorRequestMonitorAiModeAnyOfConverter : JsonConverter<AiModeMonitorRequestMonitorAiModeAnyOf>
{
    public override AiModeMonitorRequestMonitorAiModeAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequest>(root, options, out var aiModeMonitorRequestValue))
        {
            return AiModeMonitorRequestMonitorAiModeAnyOf.AiModeMonitorRequest(aiModeMonitorRequestValue);
        }
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequestMonitorAiMode>(
            root,
            options,
            out var aiModeMonitorRequestMonitorAiModeValue))
        {
            return AiModeMonitorRequestMonitorAiModeAnyOf.AiModeMonitorRequestMonitorAiMode(
                aiModeMonitorRequestMonitorAiModeValue);
        }
        return AiModeMonitorRequestMonitorAiModeAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        AiModeMonitorRequestMonitorAiModeAnyOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetAiModeMonitorRequest(out var aiModeMonitorRequestValue))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequestValue, options);
        }
        else if (value.TryGetAiModeMonitorRequestMonitorAiMode(out var aiModeMonitorRequestMonitorAiModeValue))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequestMonitorAiModeValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(AiModeMonitorRequestMonitorAiModeAnyOf)} contains no valid value to serialize.");
        }
    }
}
