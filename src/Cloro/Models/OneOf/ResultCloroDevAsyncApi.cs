using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using Cloro.Core.Extensions;
using Cloro.Core.Models;

namespace Cloro.Models.OneOf;

[JsonConverter(typeof(ResultCloroDevAsyncApiConverter))]
public record ResultCloroDevAsyncApi
{
    private readonly Optional<BatchTaskSuccessResult> _batchTaskSuccessResultValue;

    private readonly Optional<BatchTaskFailureResult> _batchTaskFailureResultValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ResultCloroDevAsyncApi(Optional<BatchTaskSuccessResult> batchTaskSuccessResultValue,
        Optional<BatchTaskFailureResult> batchTaskFailureResultValue,
        Optional<UnknownArm> unknownValue)
    {
        _batchTaskSuccessResultValue = batchTaskSuccessResultValue;
        _batchTaskFailureResultValue = batchTaskFailureResultValue;
        _unknownValue = unknownValue;
    }

    public static ResultCloroDevAsyncApi BatchTaskSuccessResult(BatchTaskSuccessResult value) =>
        new(Optional<BatchTaskSuccessResult>.Some(value), default, default);

    public static ResultCloroDevAsyncApi BatchTaskFailureResult(BatchTaskFailureResult value) =>
        new(default, Optional<BatchTaskFailureResult>.Some(value), default);

    internal static ResultCloroDevAsyncApi Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBatchTaskSuccessResult([NotNullWhen(true)] out BatchTaskSuccessResult? value) =>
        _batchTaskSuccessResultValue.TryGetValue(out value);

    public bool TryGetBatchTaskFailureResult([NotNullWhen(true)] out BatchTaskFailureResult? value) =>
        _batchTaskFailureResultValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ResultCloroDevAsyncApi(BatchTaskSuccessResult value) =>
        BatchTaskSuccessResult(value);

    public static implicit operator ResultCloroDevAsyncApi(BatchTaskFailureResult value) =>
        BatchTaskFailureResult(value);

    public TResult Match<TResult>(Func<BatchTaskSuccessResult, TResult> onBatchTaskSuccessResult,
        Func<BatchTaskFailureResult, TResult> onBatchTaskFailureResult,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetBatchTaskSuccessResult(out var batchTaskSuccessResultValue) => onBatchTaskSuccessResult(
                batchTaskSuccessResultValue),
            _ when TryGetBatchTaskFailureResult(out var batchTaskFailureResultValue) => onBatchTaskFailureResult(
                batchTaskFailureResultValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(ResultCloroDevAsyncApi)} holds no value.")
        };

    public void Match(Action<BatchTaskSuccessResult> onBatchTaskSuccessResult,
        Action<BatchTaskFailureResult> onBatchTaskFailureResult,
        Action<JsonElement> otherwise)
    {
        if (TryGetBatchTaskSuccessResult(out var batchTaskSuccessResultValue)) onBatchTaskSuccessResult(
            batchTaskSuccessResultValue);
        else if (TryGetBatchTaskFailureResult(out var batchTaskFailureResultValue)) onBatchTaskFailureResult(
            batchTaskFailureResultValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(ResultCloroDevAsyncApi)} holds no value.");
    }

    public virtual bool Equals(ResultCloroDevAsyncApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetBatchTaskSuccessResult(out var value) => other.TryGetBatchTaskSuccessResult(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBatchTaskFailureResult(out var value) => other.TryGetBatchTaskFailureResult(out var otherValue)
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

        if (TryGetBatchTaskSuccessResult(out var batchTaskSuccessResultValue))
        {
            hash.Add(0);
            hash.AddValue(batchTaskSuccessResultValue);
        }
        else if (TryGetBatchTaskFailureResult(out var batchTaskFailureResultValue))
        {
            hash.Add(1);
            hash.AddValue(batchTaskFailureResultValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class ResultCloroDevAsyncApiConverter : JsonConverter<ResultCloroDevAsyncApi>
{
    public override ResultCloroDevAsyncApi Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (!root.TryGetProperty("success", out var typeProperty) || typeProperty.ValueKind != JsonValueKind.String)
        {
            throw new JsonException("Missing or non-string 'success' discriminator field");
        }
        return typeProperty.GetString() switch
        {
            "true" => ResultCloroDevAsyncApi.BatchTaskSuccessResult(root.Deserialize<BatchTaskSuccessResult>(options)!),
            "false" => ResultCloroDevAsyncApi.BatchTaskFailureResult(root.Deserialize<BatchTaskFailureResult>(
                options)!),
            _ => ResultCloroDevAsyncApi.Unknown(root)
        };
    }

    public override void Write(Utf8JsonWriter writer, ResultCloroDevAsyncApi value, JsonSerializerOptions options)
    {
        if (value.TryGetBatchTaskSuccessResult(out var batchTaskSuccessResultValue))
        {
            JsonSerializer.Serialize(writer, batchTaskSuccessResultValue, options);
        }
        else if (value.TryGetBatchTaskFailureResult(out var batchTaskFailureResultValue))
        {
            JsonSerializer.Serialize(writer, batchTaskFailureResultValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(ResultCloroDevAsyncApi)} contains no valid value to serialize.");
        }
    }
}
