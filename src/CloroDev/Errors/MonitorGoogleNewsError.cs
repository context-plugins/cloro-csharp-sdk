using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CloroDev.Core.ErrorResponse;
using CloroDev.Core.Models;
using CloroDev.Models;

namespace CloroDev.Errors;

public sealed class MonitorGoogleNewsError : ApiError
{
    private readonly Optional<CanceledError> _canceledErrorValue;

    private readonly Optional<ConcurrentLimitError> _concurrentLimitErrorValue;

    private readonly Optional<ForbiddenError> _forbiddenErrorValue;

    private readonly Optional<IdempotencyConflictError> _idempotencyConflictErrorValue;

    private readonly Optional<InternalError> _internalErrorValue;

    private readonly Optional<RateLimitError> _rateLimitErrorValue;

    private MonitorGoogleNewsError(Optional<CanceledError> canceledErrorValue,
        Optional<ConcurrentLimitError> concurrentLimitErrorValue,
        Optional<ForbiddenError> forbiddenErrorValue,
        Optional<IdempotencyConflictError> idempotencyConflictErrorValue,
        Optional<InternalError> internalErrorValue,
        Optional<RateLimitError> rateLimitErrorValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _canceledErrorValue = canceledErrorValue;
        _concurrentLimitErrorValue = concurrentLimitErrorValue;
        _forbiddenErrorValue = forbiddenErrorValue;
        _idempotencyConflictErrorValue = idempotencyConflictErrorValue;
        _internalErrorValue = internalErrorValue;
        _rateLimitErrorValue = rateLimitErrorValue;
    }

    private static MonitorGoogleNewsError AsCanceledError(CanceledError value) =>
        new(Optional<CanceledError>.Some(value), default, default, default, default, default, default);

    private static MonitorGoogleNewsError AsConcurrentLimitError(ConcurrentLimitError value) =>
        new(default, Optional<ConcurrentLimitError>.Some(value), default, default, default, default, default);

    private static MonitorGoogleNewsError AsForbiddenError(ForbiddenError value) =>
        new(default, default, Optional<ForbiddenError>.Some(value), default, default, default, default);

    private static MonitorGoogleNewsError AsIdempotencyConflictError(IdempotencyConflictError value) =>
        new(default, default, default, Optional<IdempotencyConflictError>.Some(value), default, default, default);

    private static MonitorGoogleNewsError AsInternalError(InternalError value) =>
        new(default, default, default, default, Optional<InternalError>.Some(value), default, default);

    private static MonitorGoogleNewsError AsRateLimitError(RateLimitError value) =>
        new(default, default, default, default, default, Optional<RateLimitError>.Some(value), default);

    private static MonitorGoogleNewsError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetCanceledError([NotNullWhen(true)] out CanceledError? value) =>
        _canceledErrorValue.TryGetValue(out value);

    public bool TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value) =>
        _concurrentLimitErrorValue.TryGetValue(out value);

    public bool TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value) =>
        _forbiddenErrorValue.TryGetValue(out value);

    public bool TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value) =>
        _idempotencyConflictErrorValue.TryGetValue(out value);

    public bool TryGetInternalError([NotNullWhen(true)] out InternalError? value) =>
        _internalErrorValue.TryGetValue(out value);

    public bool TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value) =>
        _rateLimitErrorValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<CanceledError, TResult> onCanceledError,
        Func<ConcurrentLimitError, TResult> onConcurrentLimitError,
        Func<ForbiddenError, TResult> onForbiddenError,
        Func<IdempotencyConflictError, TResult> onIdempotencyConflictError,
        Func<InternalError, TResult> onInternalError,
        Func<RateLimitError, TResult> onRateLimitError,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCanceledError(out var canceledErrorValue) => onCanceledError(canceledErrorValue),
            _ when TryGetConcurrentLimitError(out var concurrentLimitErrorValue) => onConcurrentLimitError(
                concurrentLimitErrorValue),
            _ when TryGetForbiddenError(out var forbiddenErrorValue) => onForbiddenError(forbiddenErrorValue),
            _ when TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue) => onIdempotencyConflictError(
                idempotencyConflictErrorValue),
            _ when TryGetInternalError(out var internalErrorValue) => onInternalError(internalErrorValue),
            _ when TryGetRateLimitError(out var rateLimitErrorValue) => onRateLimitError(rateLimitErrorValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(MonitorGoogleNewsError)} holds no value.")
        };

    public void Match(Action<CanceledError> onCanceledError,
        Action<ConcurrentLimitError> onConcurrentLimitError,
        Action<ForbiddenError> onForbiddenError,
        Action<IdempotencyConflictError> onIdempotencyConflictError,
        Action<InternalError> onInternalError,
        Action<RateLimitError> onRateLimitError,
        Action<RawError> otherwise)
    {
        if (TryGetCanceledError(out var canceledErrorValue)) onCanceledError(canceledErrorValue);
        else if (TryGetConcurrentLimitError(out var concurrentLimitErrorValue)) onConcurrentLimitError(
            concurrentLimitErrorValue);
        else if (TryGetForbiddenError(out var forbiddenErrorValue)) onForbiddenError(forbiddenErrorValue);
        else if (TryGetIdempotencyConflictError(out var idempotencyConflictErrorValue)) onIdempotencyConflictError(
            idempotencyConflictErrorValue);
        else if (TryGetInternalError(out var internalErrorValue)) onInternalError(internalErrorValue);
        else if (TryGetRateLimitError(out var rateLimitErrorValue)) onRateLimitError(rateLimitErrorValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(MonitorGoogleNewsError)} holds no value.");
    }

    private static Task<MonitorGoogleNewsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RateLimitError>().As(AsRateLimitError),
            401 => response.Json<ForbiddenError>().As(AsForbiddenError),
            403 => response.Json<InternalError>().As(AsInternalError),
            429 => response.Json<ConcurrentLimitError>().As(AsConcurrentLimitError),
            499 => response.Json<CanceledError>().As(AsCanceledError),
            500 => response.Json<IdempotencyConflictError>().As(AsIdempotencyConflictError),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MonitorGoogleNewsError> Response { get; } = new(Create);
}
