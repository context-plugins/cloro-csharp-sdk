using System.Threading;
using System.Threading.Tasks;
using CloroDev.Core.Models;

namespace CloroDev.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
