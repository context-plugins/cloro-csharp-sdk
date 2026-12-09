using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using CloroDev.Core.Extensions;
using CloroDev.Core.Models;

namespace CloroDev.Models.AnyOf;

[JsonConverter(typeof(ResultBatchTaskResponseConverter))]
public record ResultBatchTaskResponse
{
    private readonly Optional<BatchTaskSuccessResult> _batchTaskSuccessResultValue;

    private readonly Optional<BatchTaskFailureResult> _batchTaskFailureResultValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private ResultBatchTaskResponse(Optional<BatchTaskSuccessResult> batchTaskSuccessResultValue,
        Optional<BatchTaskFailureResult> batchTaskFailureResultValue,
        Optional<UnknownArm> unknownValue)
    {
        _batchTaskSuccessResultValue = batchTaskSuccessResultValue;
        _batchTaskFailureResultValue = batchTaskFailureResultValue;
        _unknownValue = unknownValue;
    }

    public static ResultBatchTaskResponse BatchTaskSuccessResult(BatchTaskSuccessResult value) =>
        new(Optional<BatchTaskSuccessResult>.Some(value), default, default);

    public static ResultBatchTaskResponse BatchTaskFailureResult(BatchTaskFailureResult value) =>
        new(default, Optional<BatchTaskFailureResult>.Some(value), default);

    internal static ResultBatchTaskResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetBatchTaskSuccessResult([NotNullWhen(true)] out BatchTaskSuccessResult? value) =>
        _batchTaskSuccessResultValue.TryGetValue(out value);

    public bool TryGetBatchTaskFailureResult([NotNullWhen(true)] out BatchTaskFailureResult? value) =>
        _batchTaskFailureResultValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator ResultBatchTaskResponse(BatchTaskSuccessResult value) =>
        BatchTaskSuccessResult(value);

    public static implicit operator ResultBatchTaskResponse(BatchTaskFailureResult value) =>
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
            _ => throw new InvalidOperationException($"{nameof(ResultBatchTaskResponse)} holds no value.")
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
        else throw new InvalidOperationException($"{nameof(ResultBatchTaskResponse)} holds no value.");
    }

    public virtual bool Equals(ResultBatchTaskResponse? other)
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

file sealed class ResultBatchTaskResponseConverter : JsonConverter<ResultBatchTaskResponse>
{
    public override ResultBatchTaskResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<BatchTaskSuccessResult>(root, options, out var batchTaskSuccessResultValue))
        {
            return ResultBatchTaskResponse.BatchTaskSuccessResult(batchTaskSuccessResultValue);
        }
        if (JsonSerializer.TryDeserialize<BatchTaskFailureResult>(root, options, out var batchTaskFailureResultValue))
        {
            return ResultBatchTaskResponse.BatchTaskFailureResult(batchTaskFailureResultValue);
        }
        return ResultBatchTaskResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, ResultBatchTaskResponse value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(ResultBatchTaskResponse)} contains no valid value to serialize.");
        }
    }
}
