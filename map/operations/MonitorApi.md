<!-- Generated file — do not edit; regenerated with the SDK. -->

# MonitorApi — operations

Accessor: `client.MonitorApi` · Source: `src/CloroDev/Api/MonitorApi.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetGoogleProduct

- **Auth**: `options.BearerAuth`
- **Signature**: `GetGoogleProduct(GetGoogleProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleProductResponse`
- **Error**: `ApiException<GetGoogleProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [404, 410] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGoogleProductRequest` | `src/CloroDev/Requests/MonitorApi/GetGoogleProductRequest.cs` |
| `GoogleProductRequest` | `src/CloroDev/Models/GoogleProductRequest.cs` |
| `GoogleProductResponse` | `src/CloroDev/Models/GoogleProductResponse.cs` |
| `GetGoogleProductError` | `src/CloroDev/Errors/GetGoogleProductError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ValidationError` | `src/CloroDev/Models/ValidationError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |
| `NotFoundError` | `src/CloroDev/Models/NotFoundError.cs` |

### MonitorAiMode

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorAiMode(MonitorAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AiModeMonitorResponse`
- **Error**: `ApiException<MonitorAiModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorAiModeRequest` | `src/CloroDev/Requests/MonitorApi/MonitorAiModeRequest.cs` |
| `V1MonitorAimodeRequest` | `src/CloroDev/Models/V1MonitorAimodeRequest.cs` |
| `AiModeMonitorResponse` | `src/CloroDev/Models/AiModeMonitorResponse.cs` |
| `MonitorAiModeError` | `src/CloroDev/Errors/MonitorAiModeError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorBing

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorBing(MonitorBingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BingMonitorResponse`
- **Error**: `ApiException<MonitorBingError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorBingRequest` | `src/CloroDev/Requests/MonitorApi/MonitorBingRequest.cs` |
| `BingMonitorRequest` | `src/CloroDev/Models/BingMonitorRequest.cs` |
| `BingMonitorResponse` | `src/CloroDev/Models/BingMonitorResponse.cs` |
| `MonitorBingError` | `src/CloroDev/Errors/MonitorBingError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorBingAiMode

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorBingAiMode(MonitorBingAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BingAiModeMonitorResponse`
- **Error**: `ApiException<MonitorBingAiModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorBingAiModeRequest` | `src/CloroDev/Requests/MonitorApi/MonitorBingAiModeRequest.cs` |
| `BingAiModeMonitorRequest` | `src/CloroDev/Models/BingAiModeMonitorRequest.cs` |
| `BingAiModeMonitorResponse` | `src/CloroDev/Models/BingAiModeMonitorResponse.cs` |
| `MonitorBingAiModeError` | `src/CloroDev/Errors/MonitorBingAiModeError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorChatgpt

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorChatgpt(MonitorChatgptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ChatGptMonitorResponse`
- **Error**: `ApiException<MonitorChatgptError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorChatgptRequest` | `src/CloroDev/Requests/MonitorApi/MonitorChatgptRequest.cs` |
| `ChatGptMonitorRequest` | `src/CloroDev/Models/ChatGptMonitorRequest.cs` |
| `ChatGptMonitorResponse` | `src/CloroDev/Models/ChatGptMonitorResponse.cs` |
| `MonitorChatgptError` | `src/CloroDev/Errors/MonitorChatgptError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorGemini

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGemini(MonitorGeminiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GeminiMonitorResponse`
- **Error**: `ApiException<MonitorGeminiError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGeminiRequest` | `src/CloroDev/Requests/MonitorApi/MonitorGeminiRequest.cs` |
| `GeminiMonitorRequest` | `src/CloroDev/Models/GeminiMonitorRequest.cs` |
| `GeminiMonitorResponse` | `src/CloroDev/Models/GeminiMonitorResponse.cs` |
| `MonitorGeminiError` | `src/CloroDev/Errors/MonitorGeminiError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorGoogle

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGoogle(MonitorGoogleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleMonitorResponse`
- **Error**: `ApiException<MonitorGoogleError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGoogleRequest` | `src/CloroDev/Requests/MonitorApi/MonitorGoogleRequest.cs` |
| `V1MonitorGoogleRequest` | `src/CloroDev/Models/V1MonitorGoogleRequest.cs` |
| `GoogleMonitorResponse` | `src/CloroDev/Models/GoogleMonitorResponse.cs` |
| `MonitorGoogleError` | `src/CloroDev/Errors/MonitorGoogleError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorGoogleNews

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGoogleNews(MonitorGoogleNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleNewsMonitorResponse`
- **Error**: `ApiException<MonitorGoogleNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGoogleNewsRequest` | `src/CloroDev/Requests/MonitorApi/MonitorGoogleNewsRequest.cs` |
| `V1MonitorGoogleNewsRequest` | `src/CloroDev/Models/V1MonitorGoogleNewsRequest.cs` |
| `GoogleNewsMonitorResponse` | `src/CloroDev/Models/GoogleNewsMonitorResponse.cs` |
| `MonitorGoogleNewsError` | `src/CloroDev/Errors/MonitorGoogleNewsError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### MonitorMetaAi

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorMetaAi(MonitorMetaAiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `MetaAiMonitorResponse`
- **Error**: `ApiException<MonitorMetaAiError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorMetaAiRequest` | `src/CloroDev/Requests/MonitorApi/MonitorMetaAiRequest.cs` |
| `MetaAiMonitorRequest` | `src/CloroDev/Models/MetaAiMonitorRequest.cs` |
| `MetaAiMonitorResponse` | `src/CloroDev/Models/MetaAiMonitorResponse.cs` |
| `MonitorMetaAiError` | `src/CloroDev/Errors/MonitorMetaAiError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `ConcurrentLimitError` | `src/CloroDev/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/CloroDev/Models/CanceledError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |

### ResolveGoogleGoto

- **Auth**: `options.BearerAuth`
- **Signature**: `ResolveGoogleGoto(ResolveGoogleGotoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `Webhook`
- **Error**: `ApiException<ResolveGoogleGotoError>` — **Case A (typed)**
- **Error accessors**: `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [400] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [401] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [403] · `TryGetRateLimitError1([NotNullWhen(true)] out RateLimitError1? value)` [429] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [500] · `TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveGoogleGotoRequest` | `src/CloroDev/Requests/MonitorApi/ResolveGoogleGotoRequest.cs` |
| `V1MonitorGoogleGotoRequest` | `src/CloroDev/Models/V1MonitorGoogleGotoRequest.cs` |
| `Webhook` | `src/CloroDev/Models/Webhook.cs` |
| `ResolveGoogleGotoError` | `src/CloroDev/Errors/ResolveGoogleGotoError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |
| `RateLimitError1` | `src/CloroDev/Models/RateLimitError1.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |
| `NotFoundError` | `src/CloroDev/Models/NotFoundError.cs` |

