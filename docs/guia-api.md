# Documentação do Projeto CEPPEC

Esta pasta contém a documentação gerada com **DocFX**, a partir dos comentários XML docs (`///`) do código-fonte da API (`src/Ceppec.Web.Api`).

## Como gerar localmente

1. Instale o DocFX (requer .NET):
   ```bash
   dotnet tool install -g docfx
   ```

2. Gere os metadados da API (a partir dos assemblies + XML docs):
   ```bash
   docfx metadata docs/docfx.json
   ```

3. Construa o site estático:
   ```bash
   docfx build docs/docfx.json
   ```

4. O resultado fica em `docs/site/`.

## Conteúdo

- `docs/guia-api.md`: guia de integração com a API (endpoints, autenticação, idempotência).
- `docs/site/`: saída estática gerada pelo DocFX (não versionar).

## Referência da API

A referência é gerada automaticamente pelos comentários `///` dos controladores/endpoints Minimal API e dos DTOs. Mantenha os XML docs atualizados ao alterar endpoints.

O OpenAPI/Scalar também está disponível em runtime (dev): `http://localhost:8080/scalar`.
