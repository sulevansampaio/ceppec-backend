using SharedKernel;

namespace Ceppec.Web.Api.Infrastructure;

public static class CustomResults
{
    public static IResult Problem(SharedKernel.Result result)
    {
        if (result.IsSuccess) throw new InvalidOperationException("Resultado de sucesso não pode gerar Problem");

        return Results.Problem(
            title: GetTitle(result.Error),
            detail: GetDetail(result.Error),
            type: GetType(result.Error.Type),
            statusCode: GetStatusCode(result.Error.Type),
            extensions: GetExtensions(result));

        static string GetTitle(SharedKernel.Error error) => error.Type switch
        {
            SharedKernel.ErrorType.Validation => error.Code,
            SharedKernel.ErrorType.Problem => error.Code,
            SharedKernel.ErrorType.NotFound => error.Code,
            SharedKernel.ErrorType.Conflict => error.Code,
            _ => "Falha no servidor"
        };

        static string GetDetail(SharedKernel.Error error) => error.Type switch
        {
            SharedKernel.ErrorType.Validation => error.Description,
            SharedKernel.ErrorType.Problem => error.Description,
            SharedKernel.ErrorType.NotFound => error.Description,
            SharedKernel.ErrorType.Conflict => error.Description,
            _ => "Ocorreu um erro inesperado"
        };

        static string GetType(SharedKernel.ErrorType errorType) => errorType switch
        {
            SharedKernel.ErrorType.Validation => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
            SharedKernel.ErrorType.Problem => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.1",
            SharedKernel.ErrorType.NotFound => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.4",
            SharedKernel.ErrorType.Conflict => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.5.8",
            _ => "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1"
        };

        static int GetStatusCode(SharedKernel.ErrorType errorType) => errorType switch
        {
            SharedKernel.ErrorType.Validation or SharedKernel.ErrorType.Problem => StatusCodes.Status400BadRequest,
            SharedKernel.ErrorType.NotFound => StatusCodes.Status404NotFound,
            SharedKernel.ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        static Dictionary<string, object?>? GetExtensions(SharedKernel.Result result)
        {
            if (result.Error is not SharedKernel.ValidationError validationError) return null;
            return new Dictionary<string, object?> { ["errors"] = validationError.Errors };
        }
    }
}
