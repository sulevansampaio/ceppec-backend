using Ceppec.Application.Abstractions.Messaging;
using Ceppec.Application.Abstractions.Storage;
using Ceppec.Domain.Common;
using Ceppec.Domain.Media;
using Ceppec.Infrastructure.Database;
using Ceppec.Web.Api.Endpoints;
using Ceppec.Web.Api.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Ceppec.Web.Api.Endpoints.Media;

internal sealed class Media : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("api/v1/media").WithTags(Tags.Media).RequireAuthorization("Admin");

        grupo.MapPost("upload", async (
            IFormFile arquivo,
            string entidadeTipo,
            [FromQuery] Guid? entidadeId,
            [FromQuery] string tipo,
            IFileStorage storage,
            IImageProcessingService imageProcessing,
            ApplicationDbContext db,
            CancellationToken ct) =>
        {
            if (arquivo is null || arquivo.Length == 0)
                return Results.BadRequest(new { erro = "Arquivo não informado" });

            var tiposPermitidos = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
            if (!tiposPermitidos.Contains(arquivo.ContentType))
                return Results.BadRequest(new { erro = "Tipo de arquivo não permitido" });

            if (arquivo.Length > 5 * 1024 * 1024)
                return Results.BadRequest(new { erro = "Arquivo muito grande (máx. 5MB)" });

            var tipoEnum = Enum.TryParse<TipoTamanhoImagem>(tipo, true, out var t) ? t : TipoTamanhoImagem.Card;

            var processado = await imageProcessing.ProcessarAsync(arquivo.OpenReadStream(), arquivo.FileName, ct);
            var urls = new Dictionary<string, string>();

            foreach (var (tam, img) in processado.Tamanhos)
            {
                long tamanho = img.TamanhoBytes;
                int largura = img.Largura;
                int altura = img.Altura;
                Stream dados = img.Dados;

                string caminho = await storage.SaveAsync(entidadeTipo, entidadeId, tam, dados, processado.NomeOriginal, "image/webp", ct);
                dados.Dispose();

                db.ArquivosMidia.Add(new ArquivoMidia
                {
                    Id = Guid.NewGuid(),
                    Caminho = caminho,
                    NomeOriginal = processado.NomeOriginal,
                    ContentType = "image/webp",
                    TamanhoBytes = tamanho,
                    Largura = largura,
                    Altura = altura,
                    Tipo = tam,
                    EntidadeId = entidadeId,
                    EntidadeTipo = entidadeTipo,
                    CriadoEm = DateTime.UtcNow
                });

                urls[tam.ToString().ToLowerInvariant()] = storage.GetPublicUrl(caminho);
            }

            await db.SaveChangesAsync(ct);

            return Results.Ok(new { mensagem = "Upload processado", entidadeTipo, entidadeId, urls });
        })
        .WithName("UploadMedia");
    }
}
