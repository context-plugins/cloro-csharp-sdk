using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Cloro.Core.ErrorResponse;
using Cloro.Core.Models;
using Cloro.Models;

namespace Cloro.Errors;

public sealed class MonitorPerplexityError : ApiError
{
    private readonly Optional<AuthenticationErrorCloroDevMonitorApi> _authenticationErrorCloroDevMonitorApiValue;

    private readonly Optional<CanceledError> _canceledErrorValue;

    private readonly Optional<ConcurrentLimitError> _concurrentLimitErrorValue;

    private readonly Optional<ForbiddenErrorCloroDevMonitorApi> _forbiddenErrorCloroDevMonitorApiValue;

    private readonly Optional<InternalErrorCloroDevCountriesApi> _internalErrorCloroDevCountriesApiValue;

    private readonly Optional<ValidationErrorCloroDevMonitorApi> _validationErrorCloroDevMonitorApiValue;

    private MonitorPerplexityError(Optional<AuthenticationErrorCloroDevMonitorApi> authenticationErrorCloroDevMonitorApiValue,
        Optional<CanceledError> canceledErrorValue,
        Optional<ConcurrentLimitError> concurrentLimitErrorValue,
        Optional<ForbiddenErrorCloroDevMonitorApi> forbiddenErrorCloroDevMonitorApiValue,
        Optional<InternalErrorCloroDevCountriesApi> internalErrorCloroDevCountriesApiValue,
        Optional<ValidationErrorCloroDevMonitorApi> validationErrorCloroDevMonitorApiValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _authenticationErrorCloroDevMonitorApiValue = authenticationErrorCloroDevMonitorApiValue;
        _canceledErrorValue = canceledErrorValue;
        _concurrentLimitErrorValue = concurrentLimitErrorValue;
        _forbiddenErrorCloroDevMonitorApiValue = forbiddenErrorCloroDevMonitorApiValue;
        _internalErrorCloroDevCountriesApiValue = internalErrorCloroDevCountriesApiValue;
        _validationErrorCloroDevMonitorApiValue = validationErrorCloroDevMonitorApiValue;
    }

    private static MonitorPerplexityError AsAuthenticationErrorCloroDevMonitorApi(AuthenticationErrorCloroDevMonitorApi value) =>
        new(
            Optional<AuthenticationErrorCloroDevMonitorApi>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static MonitorPerplexityError AsCanceledError(CanceledError value) =>
        new(default, Optional<CanceledError>.Some(value), default, default, default, default, default);

    private static MonitorPerplexityError AsConcurrentLimitError(ConcurrentLimitError value) =>
        new(default, default, Optional<ConcurrentLimitError>.Some(value), default, default, default, default);

    private static MonitorPerplexityError AsForbiddenErrorCloroDevMonitorApi(ForbiddenErrorCloroDevMonitorApi value) =>
        new(
            default,
            default,
            default,
            Optional<ForbiddenErrorCloroDevMonitorApi>.Some(value),
            default,
            default,
            default);

    private static MonitorPerplexityError AsInternalErrorCloroDevCountriesApi(InternalErrorCloroDevCountriesApi value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<InternalErrorCloroDevCountriesApi>.Some(value),
            default,
            default);

    private static MonitorPerplexityError AsValidationErrorCloroDevMonitorApi(ValidationErrorCloroDevMonitorApi value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ValidationErrorCloroDevMonitorApi>.Some(value),
            default);

    private static MonitorPerplexityError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value) =>
        _authenticationErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public bool TryGetCanceledError([NotNullWhen(true)] out CanceledError? value) =>
        _canceledErrorValue.TryGetValue(out value);

    public bool TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value) =>
        _concurrentLimitErrorValue.TryGetValue(out value);

    public bool TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value) =>
        _forbiddenErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public bool TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value) =>
        _internalErrorCloroDevCountriesApiValue.TryGetValue(out value);

    public bool TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value) =>
        _validationErrorCloroDevMonitorApiValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AuthenticationErrorCloroDevMonitorApi, TResult> onAuthenticationErrorCloroDevMonitorApi,
        Func<CanceledError, TResult> onCanceledError,
        Func<ConcurrentLimitError, TResult> onConcurrentLimitError,
        Func<ForbiddenErrorCloroDevMonitorApi, TResult> onForbiddenErrorCloroDevMonitorApi,
        Func<InternalErrorCloroDevCountriesApi, TResult> onInternalErrorCloroDevCountriesApi,
        Func<ValidationErrorCloroDevMonitorApi, TResult> onValidationErrorCloroDevMonitorApi,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAuthenticationErrorCloroDevMonitorApi(
                out var authenticationErrorCloroDevMonitorApiValue) => onAuthenticationErrorCloroDevMonitorApi(
                authenticationErrorCloroDevMonitorApiValue),
            _ when TryGetCanceledError(out var canceledErrorValue) => onCanceledError(canceledErrorValue),
            _ when TryGetConcurrentLimitError(out var concurrentLimitErrorValue) => onConcurrentLimitError(
                concurrentLimitErrorValue),
            _ when TryGetForbiddenErrorCloroDevMonitorApi(
                out var forbiddenErrorCloroDevMonitorApiValue) => onForbiddenErrorCloroDevMonitorApi(
                forbiddenErrorCloroDevMonitorApiValue),
            _ when TryGetInternalErrorCloroDevCountriesApi(
                out var internalErrorCloroDevCountriesApiValue) => onInternalErrorCloroDevCountriesApi(
                internalErrorCloroDevCountriesApiValue),
            _ when TryGetValidationErrorCloroDevMonitorApi(
                out var validationErrorCloroDevMonitorApiValue) => onValidationErrorCloroDevMonitorApi(
                validationErrorCloroDevMonitorApiValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(MonitorPerplexityError)} holds no value.")
        };

    public void Match(Action<AuthenticationErrorCloroDevMonitorApi> onAuthenticationErrorCloroDevMonitorApi,
        Action<CanceledError> onCanceledError,
        Action<ConcurrentLimitError> onConcurrentLimitError,
        Action<ForbiddenErrorCloroDevMonitorApi> onForbiddenErrorCloroDevMonitorApi,
        Action<InternalErrorCloroDevCountriesApi> onInternalErrorCloroDevCountriesApi,
        Action<ValidationErrorCloroDevMonitorApi> onValidationErrorCloroDevMonitorApi,
        Action<RawError> otherwise)
    {
        if (TryGetAuthenticationErrorCloroDevMonitorApi(
            out var authenticationErrorCloroDevMonitorApiValue)) onAuthenticationErrorCloroDevMonitorApi(
            authenticationErrorCloroDevMonitorApiValue);
        else if (TryGetCanceledError(out var canceledErrorValue)) onCanceledError(canceledErrorValue);
        else if (TryGetConcurrentLimitError(out var concurrentLimitErrorValue)) onConcurrentLimitError(
            concurrentLimitErrorValue);
        else if (TryGetForbiddenErrorCloroDevMonitorApi(
            out var forbiddenErrorCloroDevMonitorApiValue)) onForbiddenErrorCloroDevMonitorApi(
            forbiddenErrorCloroDevMonitorApiValue);
        else if (TryGetInternalErrorCloroDevCountriesApi(
            out var internalErrorCloroDevCountriesApiValue)) onInternalErrorCloroDevCountriesApi(
            internalErrorCloroDevCountriesApiValue);
        else if (TryGetValidationErrorCloroDevMonitorApi(
            out var validationErrorCloroDevMonitorApiValue)) onValidationErrorCloroDevMonitorApi(
            validationErrorCloroDevMonitorApiValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(MonitorPerplexityError)} holds no value.");
    }

    private static Task<MonitorPerplexityError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationErrorCloroDevMonitorApi>().As(AsValidationErrorCloroDevMonitorApi),
            401 => response.Json<AuthenticationErrorCloroDevMonitorApi>().As(AsAuthenticationErrorCloroDevMonitorApi),
            403 => response.Json<ForbiddenErrorCloroDevMonitorApi>().As(AsForbiddenErrorCloroDevMonitorApi),
            429 => response.Json<ConcurrentLimitError>().As(AsConcurrentLimitError),
            499 => response.Json<CanceledError>().As(AsCanceledError),
            500 => response.Json<InternalErrorCloroDevCountriesApi>().As(AsInternalErrorCloroDevCountriesApi),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<MonitorPerplexityError> Response { get; } = new(Create);
}
