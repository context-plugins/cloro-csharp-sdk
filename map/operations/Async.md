<!-- Generated file — do not edit; regenerated with the SDK. -->

# Async — operations

Accessor: `client.Async` · Source: `src/CloroDev/Api/Async.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ClearAsyncQueue

- **Auth**: `options.BearerAuth`
- **Signature**: `ClearAsyncQueue(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ClearQueueResponse`
- **Error**: `ApiException<ClearAsyncQueueError>` — **Case A (typed)**
- **Error accessors**: `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [401] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ClearQueueResponse` | `src/CloroDev/Models/ClearQueueResponse.cs` |
| `ClearAsyncQueueError` | `src/CloroDev/Errors/ClearAsyncQueueError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |

### CreateAsyncTask

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateAsyncTask(CreateAsyncTaskRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `AsyncTaskCreateResponse`
- **Error**: `ApiException<CreateAsyncTaskError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [400] · `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [401] · `TryGetForbiddenError([NotNullWhen(true)] out ForbiddenError? value)` [403] · `TryGetIdempotencyConflictError([NotNullWhen(true)] out IdempotencyConflictError? value)` [409] · `TryGetQueueLimitError([NotNullWhen(true)] out QueueLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAsyncTaskRequest` | `src/CloroDev/Requests/Async/CreateAsyncTaskRequest.cs` |
| `BatchTaskRequest` | `src/CloroDev/Models/BatchTaskRequest.cs` |
| `AsyncTaskCreateResponse` | `src/CloroDev/Models/AsyncTaskCreateResponse.cs` |
| `CreateAsyncTaskError` | `src/CloroDev/Errors/CreateAsyncTaskError.cs` |
| `ValidationError` | `src/CloroDev/Models/ValidationError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `ForbiddenError` | `src/CloroDev/Models/ForbiddenError.cs` |
| `IdempotencyConflictError` | `src/CloroDev/Models/IdempotencyConflictError.cs` |
| `QueueLimitError` | `src/CloroDev/Models/QueueLimitError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |

### CreateBatchAsyncTasks

- **Auth**: `options.BearerAuth`
- **Signature**: `CreateBatchAsyncTasks(CreateBatchAsyncTasksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `BatchTaskResponse`
- **Error**: `ApiException<CreateBatchAsyncTasksError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationError([NotNullWhen(true)] out ValidationError? value)` [400] · `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [401] · `TryGetQueueLimitError([NotNullWhen(true)] out QueueLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateBatchAsyncTasksRequest` | `src/CloroDev/Requests/Async/CreateBatchAsyncTasksRequest.cs` |
| `BatchTaskRequest` | `src/CloroDev/Models/BatchTaskRequest.cs` |
| `BatchTaskResponse` | `src/CloroDev/Models/BatchTaskResponse.cs` |
| `CreateBatchAsyncTasksError` | `src/CloroDev/Errors/CreateBatchAsyncTasksError.cs` |
| `ValidationError` | `src/CloroDev/Models/ValidationError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `QueueLimitError` | `src/CloroDev/Models/QueueLimitError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |

### GetAsyncStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetAsyncStatus(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AsyncStatusResponse`
- **Error**: `ApiException<GetAsyncStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [401] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AsyncStatusResponse` | `src/CloroDev/Models/AsyncStatusResponse.cs` |
| `GetAsyncStatusError` | `src/CloroDev/Errors/GetAsyncStatusError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |

### GetTaskStatus

- **Auth**: `options.BearerAuth`
- **Signature**: `GetTaskStatus(GetTaskStatusRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TaskId`
- **Returns**: `TaskStatusResponse`
- **Error**: `ApiException<GetTaskStatusError>` — **Case A (typed)**
- **Error accessors**: `TryGetAuthenticationError([NotNullWhen(true)] out AuthenticationError? value)` [401] · `TryGetNotFoundError([NotNullWhen(true)] out NotFoundError? value)` [404] · `TryGetRateLimitError([NotNullWhen(true)] out RateLimitError? value)` [429] · `TryGetInternalError([NotNullWhen(true)] out InternalError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTaskStatusRequest` | `src/CloroDev/Requests/Async/GetTaskStatusRequest.cs` |
| `TaskStatusResponse` | `src/CloroDev/Models/TaskStatusResponse.cs` |
| `GetTaskStatusError` | `src/CloroDev/Errors/GetTaskStatusError.cs` |
| `AuthenticationError` | `src/CloroDev/Models/AuthenticationError.cs` |
| `NotFoundError` | `src/CloroDev/Models/NotFoundError.cs` |
| `RateLimitError` | `src/CloroDev/Models/RateLimitError.cs` |
| `InternalError` | `src/CloroDev/Models/InternalError.cs` |

