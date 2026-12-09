using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models.AnyOf;

[JsonConverter(typeof(AiModeMonitorRequest2Converter))]
public record AiModeMonitorRequest2
{
    private readonly Optional<AiModeMonitorRequest3> _aiModeMonitorRequest3Value;

    private readonly Optional<AiModeMonitorRequest1> _aiModeMonitorRequest1Value;

    private readonly Optional<UnknownArm> _unknownValue;

    private AiModeMonitorRequest2(Optional<AiModeMonitorRequest3> aiModeMonitorRequest3Value,
        Optional<AiModeMonitorRequest1> aiModeMonitorRequest1Value,
        Optional<UnknownArm> unknownValue)
    {
        _aiModeMonitorRequest3Value = aiModeMonitorRequest3Value;
        _aiModeMonitorRequest1Value = aiModeMonitorRequest1Value;
        _unknownValue = unknownValue;
    }

    public static AiModeMonitorRequest2 AiModeMonitorRequest3(AiModeMonitorRequest3 value) =>
        new(Optional<AiModeMonitorRequest3>.Some(value), default, default);

    public static AiModeMonitorRequest2 AiModeMonitorRequest1(AiModeMonitorRequest1 value) =>
        new(default, Optional<AiModeMonitorRequest1>.Some(value), default);

    internal static AiModeMonitorRequest2 Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetAiModeMonitorRequest3([NotNullWhen(true)] out AiModeMonitorRequest3? value) =>
        _aiModeMonitorRequest3Value.TryGetValue(out value);

    public bool TryGetAiModeMonitorRequest1([NotNullWhen(true)] out AiModeMonitorRequest1? value) =>
        _aiModeMonitorRequest1Value.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator AiModeMonitorRequest2(AiModeMonitorRequest3 value) => AiModeMonitorRequest3(value);

    public static implicit operator AiModeMonitorRequest2(AiModeMonitorRequest1 value) => AiModeMonitorRequest1(value);

    public TResult Match<TResult>(Func<AiModeMonitorRequest3, TResult> onAiModeMonitorRequest3,
        Func<AiModeMonitorRequest1, TResult> onAiModeMonitorRequest1,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAiModeMonitorRequest3(out var aiModeMonitorRequest3Value) => onAiModeMonitorRequest3(
                aiModeMonitorRequest3Value),
            _ when TryGetAiModeMonitorRequest1(out var aiModeMonitorRequest1Value) => onAiModeMonitorRequest1(
                aiModeMonitorRequest1Value),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(AiModeMonitorRequest2)} holds no value.")
        };

    public void Match(Action<AiModeMonitorRequest3> onAiModeMonitorRequest3,
        Action<AiModeMonitorRequest1> onAiModeMonitorRequest1,
        Action<JsonElement> otherwise)
    {
        if (TryGetAiModeMonitorRequest3(out var aiModeMonitorRequest3Value)) onAiModeMonitorRequest3(
            aiModeMonitorRequest3Value);
        else if (TryGetAiModeMonitorRequest1(out var aiModeMonitorRequest1Value)) onAiModeMonitorRequest1(
            aiModeMonitorRequest1Value);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(AiModeMonitorRequest2)} holds no value.");
    }

    public virtual bool Equals(AiModeMonitorRequest2? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetAiModeMonitorRequest3(out var value) => other.TryGetAiModeMonitorRequest3(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetAiModeMonitorRequest1(out var value) => other.TryGetAiModeMonitorRequest1(out var otherValue)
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

        if (TryGetAiModeMonitorRequest3(out var aiModeMonitorRequest3Value))
        {
            hash.Add(0);
            hash.AddValue(aiModeMonitorRequest3Value);
        }
        else if (TryGetAiModeMonitorRequest1(out var aiModeMonitorRequest1Value))
        {
            hash.Add(1);
            hash.AddValue(aiModeMonitorRequest1Value);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class AiModeMonitorRequest2Converter : JsonConverter<AiModeMonitorRequest2>
{
    public override AiModeMonitorRequest2 Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequest3>(root, options, out var aiModeMonitorRequest3Value))
        {
            return AiModeMonitorRequest2.AiModeMonitorRequest3(aiModeMonitorRequest3Value);
        }
        if (JsonSerializer.TryDeserialize<AiModeMonitorRequest1>(root, options, out var aiModeMonitorRequest1Value))
        {
            return AiModeMonitorRequest2.AiModeMonitorRequest1(aiModeMonitorRequest1Value);
        }
        return AiModeMonitorRequest2.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, AiModeMonitorRequest2 value, JsonSerializerOptions options)
    {
        if (value.TryGetAiModeMonitorRequest3(out var aiModeMonitorRequest3Value))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequest3Value, options);
        }
        else if (value.TryGetAiModeMonitorRequest1(out var aiModeMonitorRequest1Value))
        {
            JsonSerializer.Serialize(writer, aiModeMonitorRequest1Value, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(AiModeMonitorRequest2)} contains no valid value to serialize.");
        }
    }
}
