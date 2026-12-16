<!-- Generated file — do not edit; regenerated with the SDK. -->

# MonitorApi — operations

Accessor: `client.MonitorApi` · Source: `src/Cloro/Api/MonitorApi.cs` · 11 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetGoogleProduct

- **Auth**: `options.BearerAuth`
- **Signature**: `GetGoogleProduct(GetGoogleProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleProductResponse`
- **Result**: `Task<ApiResult<GoogleProductResponse, GetGoogleProductError>> GetGoogleProductAsResult(GetGoogleProductRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetGoogleProductError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value)` [404, 410] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetExternalServiceError([NotNullWhen(true)] out ExternalServiceError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetGoogleProductRequest` | `src/Cloro/Requests/MonitorApi/GetGoogleProductRequest.cs` |
| `GoogleProductRequest` | `src/Cloro/Models/GoogleProductRequest.cs` |
| `GoogleProductResponse` | `src/Cloro/Models/GoogleProductResponse.cs` |
| `GetGoogleProductError` | `src/Cloro/Errors/GetGoogleProductError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `NotFoundError` | `src/Cloro/Models/NotFoundError.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |
| `ExternalServiceError` | `src/Cloro/Models/ExternalServiceError.cs` |

### MonitorAiMode

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorAiMode(MonitorAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AiModeMonitorResponse`
- **Result**: `Task<ApiResult<AiModeMonitorResponse, MonitorAiModeError>> MonitorAiModeAsResult(MonitorAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorAiModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorAiModeRequest` | `src/Cloro/Requests/MonitorApi/MonitorAiModeRequest.cs` |
| `AiModeMonitorRequestMonitorAiModeAnyOf` | `src/Cloro/Models/AnyOf/AiModeMonitorRequestMonitorAiModeAnyOf.cs` |
| `AiModeMonitorResponse` | `src/Cloro/Models/AiModeMonitorResponse.cs` |
| `MonitorAiModeError` | `src/Cloro/Errors/MonitorAiModeError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorBingAiMode

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorBingAiMode(MonitorBingAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BingAiModeMonitorResponse`
- **Result**: `Task<ApiResult<BingAiModeMonitorResponse, MonitorBingAiModeError>> MonitorBingAiModeAsResult(MonitorBingAiModeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorBingAiModeError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorBingAiModeRequest` | `src/Cloro/Requests/MonitorApi/MonitorBingAiModeRequest.cs` |
| `BingAiModeMonitorRequest` | `src/Cloro/Models/BingAiModeMonitorRequest.cs` |
| `BingAiModeMonitorResponse` | `src/Cloro/Models/BingAiModeMonitorResponse.cs` |
| `MonitorBingAiModeError` | `src/Cloro/Errors/MonitorBingAiModeError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorChatgpt

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorChatgpt(MonitorChatgptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `ChatGptMonitorResponse`
- **Result**: `Task<ApiResult<ChatGptMonitorResponse, MonitorChatgptError>> MonitorChatgptAsResult(MonitorChatgptRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorChatgptError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorChatgptRequest` | `src/Cloro/Requests/MonitorApi/MonitorChatgptRequest.cs` |
| `ChatGptMonitorRequest` | `src/Cloro/Models/ChatGptMonitorRequest.cs` |
| `ChatGptMonitorResponse` | `src/Cloro/Models/ChatGptMonitorResponse.cs` |
| `MonitorChatgptError` | `src/Cloro/Errors/MonitorChatgptError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorCopilot

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorCopilot(MonitorCopilotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `CopilotMonitorResponse`
- **Result**: `Task<ApiResult<CopilotMonitorResponse, MonitorCopilotError>> MonitorCopilotAsResult(MonitorCopilotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorCopilotError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorCopilotRequest` | `src/Cloro/Requests/MonitorApi/MonitorCopilotRequest.cs` |
| `CopilotMonitorRequest` | `src/Cloro/Models/CopilotMonitorRequest.cs` |
| `CopilotMonitorResponse` | `src/Cloro/Models/CopilotMonitorResponse.cs` |
| `MonitorCopilotError` | `src/Cloro/Errors/MonitorCopilotError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorGemini

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGemini(MonitorGeminiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GeminiMonitorResponse`
- **Result**: `Task<ApiResult<GeminiMonitorResponse, MonitorGeminiError>> MonitorGeminiAsResult(MonitorGeminiRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorGeminiError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGeminiRequest` | `src/Cloro/Requests/MonitorApi/MonitorGeminiRequest.cs` |
| `GeminiMonitorRequest` | `src/Cloro/Models/GeminiMonitorRequest.cs` |
| `GeminiMonitorResponse` | `src/Cloro/Models/GeminiMonitorResponse.cs` |
| `MonitorGeminiError` | `src/Cloro/Errors/MonitorGeminiError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorGoogle

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGoogle(MonitorGoogleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleMonitorResponse`
- **Result**: `Task<ApiResult<GoogleMonitorResponse, MonitorGoogleError>> MonitorGoogleAsResult(MonitorGoogleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorGoogleError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGoogleRequest` | `src/Cloro/Requests/MonitorApi/MonitorGoogleRequest.cs` |
| `GoogleMonitorRequestMonitorGoogleAnyOf` | `src/Cloro/Models/AnyOf/GoogleMonitorRequestMonitorGoogleAnyOf.cs` |
| `GoogleMonitorResponse` | `src/Cloro/Models/GoogleMonitorResponse.cs` |
| `MonitorGoogleError` | `src/Cloro/Errors/MonitorGoogleError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorGoogleNews

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGoogleNews(MonitorGoogleNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleNewsMonitorResponse`
- **Result**: `Task<ApiResult<GoogleNewsMonitorResponse, MonitorGoogleNewsError>> MonitorGoogleNewsAsResult(MonitorGoogleNewsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorGoogleNewsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGoogleNewsRequest` | `src/Cloro/Requests/MonitorApi/MonitorGoogleNewsRequest.cs` |
| `GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf` | `src/Cloro/Models/AnyOf/GoogleNewsMonitorRequestMonitorGoogleNewsAnyOf.cs` |
| `GoogleNewsMonitorResponse` | `src/Cloro/Models/GoogleNewsMonitorResponse.cs` |
| `MonitorGoogleNewsError` | `src/Cloro/Errors/MonitorGoogleNewsError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorGrok

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorGrok(MonitorGrokRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GrokMonitorResponse`
- **Result**: `Task<ApiResult<GrokMonitorResponse, MonitorGrokError>> MonitorGrokAsResult(MonitorGrokRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorGrokError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorGrokRequest` | `src/Cloro/Requests/MonitorApi/MonitorGrokRequest.cs` |
| `GrokMonitorRequest` | `src/Cloro/Models/GrokMonitorRequest.cs` |
| `GrokMonitorResponse` | `src/Cloro/Models/GrokMonitorResponse.cs` |
| `MonitorGrokError` | `src/Cloro/Errors/MonitorGrokError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### MonitorPerplexity

- **Auth**: `options.BearerAuth`
- **Signature**: `MonitorPerplexity(MonitorPerplexityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `PerplexityMonitorResponse`
- **Result**: `Task<ApiResult<PerplexityMonitorResponse, MonitorPerplexityError>> MonitorPerplexityAsResult(MonitorPerplexityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<MonitorPerplexityError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetForbiddenErrorCloroDevMonitorApi([NotNullWhen(true)] out ForbiddenErrorCloroDevMonitorApi? value)` [403] · `TryGetConcurrentLimitError([NotNullWhen(true)] out ConcurrentLimitError? value)` [429] · `TryGetCanceledError([NotNullWhen(true)] out CanceledError? value)` [499] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `MonitorPerplexityRequest` | `src/Cloro/Requests/MonitorApi/MonitorPerplexityRequest.cs` |
| `PerplexityMonitorRequest` | `src/Cloro/Models/PerplexityMonitorRequest.cs` |
| `PerplexityMonitorResponse` | `src/Cloro/Models/PerplexityMonitorResponse.cs` |
| `MonitorPerplexityError` | `src/Cloro/Errors/MonitorPerplexityError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `ForbiddenErrorCloroDevMonitorApi` | `src/Cloro/Models/ForbiddenErrorCloroDevMonitorApi.cs` |
| `ConcurrentLimitError` | `src/Cloro/Models/ConcurrentLimitError.cs` |
| `CanceledError` | `src/Cloro/Models/CanceledError.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |

### ResolveGoogleGoto

- **Auth**: `options.BearerAuth`
- **Signature**: `ResolveGoogleGoto(ResolveGoogleGotoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `GoogleGotoResponse`
- **Result**: `Task<ApiResult<GoogleGotoResponse, ResolveGoogleGotoError>> ResolveGoogleGotoAsResult(ResolveGoogleGotoRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResolveGoogleGotoError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationErrorCloroDevMonitorApi([NotNullWhen(true)] out ValidationErrorCloroDevMonitorApi? value)` [400] · `TryGetAuthenticationErrorCloroDevMonitorApi([NotNullWhen(true)] out AuthenticationErrorCloroDevMonitorApi? value)` [401] · `TryGetRateLimitErrorCloroDevMonitorApi([NotNullWhen(true)] out RateLimitErrorCloroDevMonitorApi? value)` [429] · `TryGetInternalErrorCloroDevCountriesApi([NotNullWhen(true)] out InternalErrorCloroDevCountriesApi? value)` [500] · `TryGetExternalServiceError([NotNullWhen(true)] out ExternalServiceError? value)` [502] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResolveGoogleGotoRequest` | `src/Cloro/Requests/MonitorApi/ResolveGoogleGotoRequest.cs` |
| `GoogleGotoRequest` | `src/Cloro/Models/GoogleGotoRequest.cs` |
| `GoogleGotoResponse` | `src/Cloro/Models/GoogleGotoResponse.cs` |
| `ResolveGoogleGotoError` | `src/Cloro/Errors/ResolveGoogleGotoError.cs` |
| `ValidationErrorCloroDevMonitorApi` | `src/Cloro/Models/ValidationErrorCloroDevMonitorApi.cs` |
| `AuthenticationErrorCloroDevMonitorApi` | `src/Cloro/Models/AuthenticationErrorCloroDevMonitorApi.cs` |
| `RateLimitErrorCloroDevMonitorApi` | `src/Cloro/Models/RateLimitErrorCloroDevMonitorApi.cs` |
| `InternalErrorCloroDevCountriesApi` | `src/Cloro/Models/InternalErrorCloroDevCountriesApi.cs` |
| `ExternalServiceError` | `src/Cloro/Models/ExternalServiceError.cs` |

