using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Errors;

public class RegraNegocioException(string mensagem, int status = StatusCodes.Status409Conflict)
    : Exception(mensagem)
{
    public int Status { get; } = status;
}

// Outras exceções seguem para o tratamento padrão: 500 em ProblemDetails, com log.
public class RegraNegocioHandler(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception ex, CancellationToken ct)
    {
        if (ex is Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
            ex = new RegraNegocioException("O chamado foi alterado ao mesmo tempo. Tente de novo.");
        if (ex is not RegraNegocioException regra) return false;

        context.Response.StatusCode = regra.Status;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = regra.Status,
                Title = "Regra de negócio violada",
                Detail = regra.Message
            }
        });
    }
}
