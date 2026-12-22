# CEPPEC - Loja Virtual do Cerrado (API)

Backend da loja virtual do **CEPPEC** (Centro de Produção, Pesquisa e Capacitação do Cerrado — ONG no Assentamento Andalucia, Nioaque/MS), instituição que concentra, promove e organiza a cadeia produtiva dos frutos do Cerrado, com **presidência exclusivamente feminina por regimento**.

Esta API substitui os mocks do front (Next.js: loja, notícias, receitas, conta/checkout em UI demo).

## Stack e hospedagem

- **C# / .NET 10**, ASP.NET Core, Minimal APIs
- **PostgreSQL 17** (um único banco)
- Tudo roda num **VPS único** junto com o front (Next.js) e o Postgres, atrás de **Nginx/Cloudflare**
- **Docker Compose** para os três serviços (front, api, db) + volume para mídia e para o Postgres
- Projeto pequeno, bem feito, sem over-engineering: nada de microsserviços, filas distribuídas ou abstrações para escala que não existe

## Arquitetura

Camadas (separação física):

| Camada | Responsabilidade | Dependências |
|--------|------------------|--------------|
| **Domain** | Entidades, regras de negócio, factory methods, guard clauses | Nenhuma (apenas SharedKernel) |
| **Application** | Casos de uso (CQRS: Commands escrevem via EF Core; Queries leem projeções diretas `AsNoTracking`) | Domain, SharedKernel |
| **Infrastructure** | EF Core, storage local (ImageSharp → WebP), e-mail, gateway de pagamento, CEP/frete, JWT, refresh token | Application |
| **Web.Api** | Minimal APIs (`/api/v1`), composition root, Scalar, ProblemDetails, CORS, health checks | Infrastructure |

- **CQRS** com separação física de Commands e Queries sobre o **mesmo banco**. Sem event sourcing, sem dois bancos.
- **Mediator**: pacote próprio do desenvolvedor. Até estar disponível, existe uma implementação mínima em `Ceppec.Infrastructure.Mediator.Mediator` (veja abaixo).
- **Validação**: `DataAnnotations` / `IValidatableObject` nos requests + validação de domínio nas entidades (factory methods, guard clauses). Sem FluentValidation.
- **Middleware global de erro**: `ProblemDetails` (RFC 7807), mapeamento de exceções de domínio/validação, log estruturado com correlation id, nunca vaza stack trace em produção.
- **CORS** por ambiente (origem do front em produção, localhost em dev).
- **Endpoints Minimal API** separados por recurso (`MapProdutos`, `MapPedidos`, etc.), versionamento por prefixo `/api/v1`.
- **Documentação da API**: Scalar (OpenAPI gerado pelo ASP.NET Core).
- **Documentação do projeto**: DocFX (guias + referência a partir dos XML docs).
- **Regionalização**: `pt-BR` (moeda/data/mensagens), estrutura pronta para outras cultures via `RequestLocalization`.
- **Retry**: `Microsoft.Extensions.Http.Resilience` / Polly nas chamadas externas (gateway de pagamento, e-mail, CEP/frete).
- **Idempotência**: header `Idempotency-Key` nos POSTs críticos (criar pedido, pagamento), registro da chave + hash do payload + resposta, expiração configurável. Webhook do gateway idempotente por id do evento.

## Domínio coberto

- **Catálogo**: produtos (7 seedados), gramaturas 50g/100g com preço por gramatura (Segredo do Cerrado é caixa 30g), informação nutricional estruturada (placeholder aguardando laudo real), fotos.
- **Conta**: cadastro/login e-mail+senha (hash forte PBKDF2), JWT curto + refresh token rotativo, perfil completo (CPF validado, nascimento, WhatsApp, endereço com CEP), papéis cliente e admin.
- **Pedidos**: carrinho → checkout transparente (Pix, cartão, boleto via gateway tipo Mercado Pago — implementação demonstrativa), entrega por envio ou retirada em Nioaque, acompanhamento de status.
- **Notícias e Receitas**: CRUD admin (foto, ingredientes, passos, tempo, porções, produto relacionado); cliente lê e avalia (estrelas + comentário). Slugs para SEO.
- **Mídia**: upload de imagens pelo admin, armazenamento local em volume dedicado servido pelo Nginx, abstração `IFileStorage` (local agora; Cloudflare R2 depois). Validação tipo/tamanho, redimensiona e converte WebP, gera thumb/card/full, nunca serve o original cru.
- **Parceiros/apoiadores**: cadastro simples com logo (footer).

## Como rodar

### Pré-requisitos
- [Docker](https://docs.docker.com/engine/install/) e Docker Compose
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (para rodar/testar localmente sem Docker)

### Com Docker Compose (recomendado)

```bash
# Na raiz do repositório
docker compose up --build -d
```

Serviços expostos:
- API: http://localhost:8080
- Documentação interativa (Scalar, só em dev): http://localhost:8080/scalar
- Health check: http://localhost:8080/health
- Nginx (proxy reverso): http://localhost:8082
- Seq (logs, dev): http://localhost:5341 (se ativado)

### Variáveis de ambiente

Crie um `.env` na raiz (ou defina no ambiente do VPS):

```env
DB_PASSWORD=senha_do_banco
JWT_SECRET=chave-secreta-forte-para-producao
CORS_ORIGIN=https://ceppec.org.br
```

Em desenvolvimento (`docker compose` usa `appsettings.Development.json`), valores de exemplo já estão definidos. **Não comite segredos reais.**

### Sem Docker (desenvolvimento local)

```bash
# Banco: rode um Postgres local ou ajuste a ConnectionStrings:Database em appsettings.Development.json
dotnet run --project src/Ceppec.Web.Api
```

A API escuta em `http://localhost:8080`. O Scalar fica disponível em `/scalar`.

## Migrations

As migrations EF Core versionadas ficam em `src/Ceppec.Infrastructure/Database/Migrations`. A migration inicial (`InitialCreate`) cria todas as tabelas e **seeda os 7 produtos** do catálogo com gramaturas 50g/100g e informações nutricionais marcadas como placeholder.

```bash
# Criar uma nova migration
dotnet ef migrations add NomeDaMigration \
  --project src/Ceppec.Infrastructure \
  --startup-project src/Ceppec.Web.Api \
  --output-dir src/Ceppec.Infrastructure/Database/Migrations

# Aplicar (no Docker isso acontece automaticamente ao iniciar a API em dev)
dotnet ef database update --project src/Ceppec.Infrastructure --startup-project src/Ceppec.Web.Api
```

## Backup

Script de dump do Postgres + rsync da pasta de mídia para fora do VPS. Exemplo (`backup.sh`):

```bash
#!/bin/bash
set -euo pipefail

BACKUP_DIR="/backups/ceppec"
DATE=$(date +%Y%m%d_%H%M%S)
mkdir -p "$BACKUP_DIR"

# Dump do banco
docker exec ceppec-db pg_dump -U postgres ceppec > "$BACKUP_DIR/db_$DATE.sql"

# Mídia
rsync -avz /var/lib/ceppec/media/ usuario@servidor-backup:/backups/ceppec/media/

# Rotação: manter últimos 7 dias
find "$BACKUP_DIR" -name "db_*.sql" -mtime +7 -delete
```

Documentado e a ser agendado via cron no VPS.

## Testes

```bash
dotnet test Ceppec.slnx --configuration Release
```

- **Unitários**: domínio e handlers principais (InMemory).
- **Integração**: endpoints críticos (pedido, pagamento webhook, auth) com Testcontainers (requer Docker).
- Cobertura medida com `coverlet` e relatório no CI (meta pragmática, sem perseguir 100%).

## CI (GitHub Actions)

`.github/workflows/build.yml`: build + testes em `ubuntu-latest` com .NET 10. Publica relatório de cobertura (coverlet). Deploy é manual (`docker compose up`) documentado neste README.

## Observabilidade mínima

- Log estruturado (Serilog) com correlation id.
- Health check `/health` (banco).
- OpenTelemetry (traces/métricas) exportável via `OTEL_EXPORTER_OTLP_ENDPOINT`.

### Seq (ativo por padrão em desenvolvimento)

O **Seq** está configurado no `appsettings.Development.json` e recebe logs estruturados da API.

- Endpoint do Seq: `http://seq:5341` (dentro do Docker) ou `http://localhost:5341` se você subir o container do Seq.
- Para ativar o container do Seq no `docker-compose.yml`, descomente o serviço `seq` e aponte a variável `Serilog__WriteTo__Seq__ServerUrl` para `http://seq:5341`.

### Grafana (opcional, comentado no compose)

O `docker-compose.yml` já traz comentados os serviços **Loki**, **Prometheus** e **Grafana** para futura ativação.

Para ativar:

1. Descomente os blocos `loki`, `prometheus` e `grafana` em `docker-compose.yml`.
2. Defina a variável de ambiente na API:
   ```env
   OTEL_EXPORTER_OTLP_ENDPOINT=http://tempo:4317
   OTEL_EXPORTER_OTLP_PROTOCOL=http/protobuf
   ```
3. Acesse o Grafana em `http://localhost:3001` (usuário: `admin`, senha: `admin` ou a definida em `GF_SECURITY_ADMIN_PASSWORD`).

**Adendo (2026-12-20):** o mini-framework do desenvolvedor usa Seq (gratuito limitado). Avaliar/trocar para **Grafana** (Loki logs, Prometheus métricas, Grafana dashboards) se mais viável no VPS único. Tudo em containers no mesmo compose.

## Onde encaixar o pacote de mediator do desenvolvedor

O projeto programa contra a abstração `Ceppec.Application.Abstractions.Messaging.IMediator`. Até o pacote do desenvolvedor estar disponível, existe uma implementação mínima em `Ceppec.Infrastructure.Mediator.Mediator`.

Quando o pacote estiver disponível:

1. Remova/ignore `Ceppec.Infrastructure.Mediator.Mediator`.
2. Implemente `IMediator` com o pacote do desenvolvedor.
3. Registre no DI em `Ceppec.Infrastructure.DependencyInjection.AddServices`:
   ```csharp
   services.AddScoped<IMediator, MediatorDoDesenvolvedor>();
   ```
4. O restante da aplicação (endpoints injetam `ICommandHandler`/`IQueryHandler` diretamente via DI) não muda.

## O que NÃO foi feito (pendentes honestos)

- Gateway de pagamento real (Mercado Pago): implementação demonstrativa (mock) em `Ceppec.Infrastructure.Payment.MercadoPagoPaymentProvider`.
- OAuth real (Google, Facebook, Apple, Microsoft): interfaces prontas, integração pendente.
- Laudo nutricional real: tabela nutricional atual é **placeholder**, aguardando laudo.
- Preços e frete reais: valores demonstrativos em `Ceppec.Infrastructure.Shipping.TabelaShippingProvider`.
- Observabilidade completa com Grafana/Loki/Prometheus (pendente, ver adendo).
- Testes de integração exigem Docker (Testcontainers) e não rodam neste ambiente sem ele.
- Testes de arquitetura (NetArchTest, `tests/Ceppec.ArchitectureTests`): mantidos fora da solução por um problema do SDK .NET 10 (11.0.100) que gera atributos de assembly duplicados (CS0579) e não resolve referências de projeto. Pendente: reintegrar após correção de ambiente.

## Segurança e LGPD

- Senhas com hash forte (PBKDF2, 500k iterações, SHA-512).
- JWT curto (30 min) + refresh token rotativo.
- Rate limiting nos endpoints de auth.
- CPF/dados pessoais não são logados nem expostos em DTOs públicos sem necessidade.
- Headers de segurança via Nginx.
