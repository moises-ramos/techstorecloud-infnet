using Microsoft.EntityFrameworkCore;
using TechStore.Api.Middleware;
using TechStore.Infrastructure.Data;

namespace TechStore.Api.Extensions;

public static class ExtensoesDePipeline
{
    public static WebApplication ConfigurarPipelineHttp(this WebApplication aplicacao)
    {
        aplicacao.UseMiddleware<MiddlewareDeExcecoes>();
        aplicacao.UseSwagger();
        aplicacao.UseSwaggerUI(opcoes =>
        {
            opcoes.SwaggerEndpoint("/swagger/v1/swagger.json", "TechStore API v1");
            opcoes.RoutePrefix = "swagger";
        });

        aplicacao.UseCors("PermitirFrontend");
        aplicacao.UseHttpsRedirection();
        aplicacao.UseAuthentication();
        aplicacao.UseAuthorization();
        aplicacao.MapControllers();
        aplicacao.MapHealthChecks("/health");

        return aplicacao;
    }

    public static async Task AplicarMigracoesAsync(this WebApplication aplicacao)
    {
        using var escopo = aplicacao.Services.CreateScope();
        var registrador = escopo.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            var contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();
            await contexto.Database.MigrateAsync();
            registrador.LogInformation("Migrações aplicadas com sucesso no banco de dados.");
        }
        catch (Exception excecao)
        {
            registrador.LogError(excecao, "Erro ao aplicar migrações no banco de dados.");
        }
    }
}
