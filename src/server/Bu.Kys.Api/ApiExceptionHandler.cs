using Bu.Kys.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Bu.Kys.Api;

public sealed class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, "Geçersiz istek"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Giriş başarısız"),
            ForbiddenException => (StatusCodes.Status403Forbidden, "Yetkiniz yok"),
            NotFoundException => (StatusCodes.Status404NotFound, "Kayıt bulunamadı"),
            ConflictException => (StatusCodes.Status409Conflict, "Kayıt çakışması"),
            _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen hata")
        };
        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == 500
                    ? "İşlem tamamlanamadı. Korelasyon kimliğiyle sistem yöneticisine başvurun."
                    : exception.Message
            },
            Exception = exception
        });
    }
}
