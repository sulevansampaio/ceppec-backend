using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ceppec.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "arquivos_midia",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    caminho = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    nome_original = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tamanho_bytes = table.Column<long>(type: "bigint", nullable: false),
                    largura = table.Column<int>(type: "integer", nullable: true),
                    altura = table.Column<int>(type: "integer", nullable: true),
                    tipo = table.Column<int>(type: "integer", nullable: false),
                    entidade_id = table.Column<Guid>(type: "uuid", nullable: true),
                    entidade_tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_arquivos_midia", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "avaliacoes_conteudo",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    conteudo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_conteudo = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nota = table.Column<int>(type: "integer", nullable: false),
                    comentario = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_avaliacoes_conteudo", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "enderecos_usuarios",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    cep = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    logradouro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    numero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    complemento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    bairro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    uf = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    principal = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_enderecos_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "idempotencias",
                schema: "public",
                columns: table => new
                {
                    chave = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    payload_hash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    resposta_json = table.Column<string>(type: "text", nullable: true),
                    status_code = table.Column<int>(type: "integer", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expira_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_idempotencias", x => x.chave);
                });

            migrationBuilder.CreateTable(
                name: "noticias",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    resumo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    conteudo_html = table.Column<string>(type: "text", nullable: true),
                    foto_caminho = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    publicado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_noticias", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pagamentos",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gateway_transaction_id = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    metodo = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    valor = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pagamentos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "parceiros",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    tipo = table.Column<int>(type: "integer", nullable: false),
                    logo_caminho = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    site = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    descricao = table.Column<string>(type: "text", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    ordem_exibicao = table.Column<int>(type: "integer", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_parceiros", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "pedidos",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    total = table.Column<decimal>(type: "numeric(12,2)", nullable: false),
                    forma_pagamento = table.Column<int>(type: "integer", nullable: false),
                    tipo_entrega = table.Column<int>(type: "integer", nullable: false),
                    endereco_cep = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    endereco_logradouro = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    endereco_numero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    endereco_complemento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    endereco_bairro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    endereco_cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    endereco_uf = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    concluido_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pedidos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "produtos",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    sku = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    descricao_curta = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    descricao = table.Column<string>(type: "text", nullable: true),
                    categoria = table.Column<int>(type: "integer", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deletado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    informacao_nutricional_placeholder = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_produtos", x => x.id);
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "produtos",
                columns: new[] { "id", "ativo", "categoria", "criado_em", "descricao", "descricao_curta", "informacao_nutricional_placeholder", "nome", "sku", "atualizado_em", "deletado_em" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111101"), true, 0, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Farinha tradicional de urucu para temperos e colorau.", "Farinha de urucu moída, 100% natural.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Farinha de Urucu", "URU-050", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111102"), true, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Polpa de buriti congelada, rica em vitamina A.", "Polpa de buriti.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Polpa de Buriti", "BUR-100", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111103"), true, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Óleo de pequi extraído a partir da polpa do fruto.", "Óleo de pequi.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Óleo de Pequi", "PEQ-100", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111104"), true, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Chá de ervas do Cerrado, catuaba e companhia.", "Chá de catuaba.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Chá de Catuaba", "CAT-050", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111105"), true, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Doce tradicional de cumaru com sabor de baunilha do Cerrado.", "Doce de cumaru.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Doce de Cumaru", "CUM-100", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111106"), true, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pimenta biquinho desidratada do Cerrado.", "Pimenta biquinho.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Pimenta Biquinho", "BIQ-050", null, null },
                    { new Guid("11111111-1111-1111-1111-111111111107"), true, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Farinha de cumaru para panificação e bolos.", "Farinha de cumaru.", "Valores nutricionais sob consulta (placeholder aguardando laudo).", "Farinha de Cumaru", "FAR-100", null, null }
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "gramaturas",
                columns: new[] { "id", "ativo", "nome", "peso_grama", "preco", "produto_id" },
                values: new object[,]
                {
                    { new Guid("22222222-2222-2222-2222-222222222101"), true, "50g", 50, 12.00m, new Guid("11111111-1111-1111-1111-111111111101") },
                    { new Guid("22222222-2222-2222-2222-222222222102"), true, "100g", 100, 22.00m, new Guid("11111111-1111-1111-1111-111111111101") },
                    { new Guid("22222222-2222-2222-2222-222222222103"), true, "100g", 100, 18.00m, new Guid("11111111-1111-1111-1111-111111111102") },
                    { new Guid("22222222-2222-2222-2222-222222222104"), true, "100g", 100, 35.00m, new Guid("11111111-1111-1111-1111-111111111103") },
                    { new Guid("22222222-2222-2222-2222-222222222105"), true, "50g", 50, 14.00m, new Guid("11111111-1111-1111-1111-111111111104") },
                    { new Guid("22222222-2222-2222-2222-222222222106"), true, "100g", 100, 20.00m, new Guid("11111111-1111-1111-1111-111111111105") },
                    { new Guid("22222222-2222-2222-2222-222222222107"), true, "50g", 50, 9.00m, new Guid("11111111-1111-1111-1111-111111111106") },
                    { new Guid("22222222-2222-2222-2222-222222222108"), true, "100g", 100, 16.00m, new Guid("11111111-1111-1111-1111-111111111107") }
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "informacoes_nutricionais",
                columns: new[] { "id", "atualizado_em", "carboidratos_g", "eh_placeholder", "fibra_g", "gorduras_g", "gorduras_saturadas_g", "percentual_vd_calorias", "porcao_grama", "proteinas_g", "sodio_mg", "produto_id", "calorias" },
                values: new object[,]
                {
                    { new Guid("33333333-3333-3333-3333-333333333101"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111101"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333102"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111102"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333103"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111103"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333104"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111104"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333105"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111105"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333106"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111106"), 0m },
                    { new Guid("33333333-3333-3333-3333-333333333107"), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 0m, true, 0m, 0m, 0m, 0m, 100, 0m, 0m, new Guid("11111111-1111-1111-1111-111111111107"), 0m }
                });

            migrationBuilder.CreateTable(
                name: "receitas",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ingredientes = table.Column<string>(type: "jsonb", nullable: false),
                    passos = table.Column<string>(type: "jsonb", nullable: false),
                    tempo_preparo_minutos = table.Column<int>(type: "integer", nullable: false),
                    porcoes = table.Column<int>(type: "integer", nullable: false),
                    produto_relacionado_id = table.Column<Guid>(type: "uuid", nullable: true),
                    titulo = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    resumo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    conteudo_html = table.Column<string>(type: "text", nullable: true),
                    foto_caminho = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    publicado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_receitas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refresh_tokens",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    usuario_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    expira_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revogado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    substituido_por_token = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refresh_tokens", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sobrenome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    senha_hash = table.Column<string>(type: "text", nullable: false),
                    papel = table.Column<int>(type: "integer", nullable: false),
                    cpf = table.Column<string>(type: "character varying(14)", maxLength: 14, nullable: true),
                    data_nascimento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    whatsapp = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    email_confirmado = table.Column<bool>(type: "boolean", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "itens_pedido",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    pedido_id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    gramatura_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantidade = table.Column<int>(type: "integer", nullable: false),
                    preco_unitario = table.Column<decimal>(type: "numeric(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_itens_pedido", x => x.id);
                    table.ForeignKey(
                        name: "fk_itens_pedido_pedidos_pedido_id",
                        column: x => x.pedido_id,
                        principalSchema: "public",
                        principalTable: "pedidos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "gramaturas",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    peso_grama = table.Column<int>(type: "integer", nullable: false),
                    preco = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_gramaturas", x => x.id);
                    table.ForeignKey(
                        name: "fk_gramaturas_produtos_produto_id",
                        column: x => x.produto_id,
                        principalSchema: "public",
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "informacoes_nutricionais",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    porcao_grama = table.Column<int>(type: "integer", nullable: false),
                    calorias = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    carboidratos_g = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    proteinas_g = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    gorduras_g = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    gorduras_saturadas_g = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    fibra_g = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    sodio_mg = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    percentual_vd_calorias = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    eh_placeholder = table.Column<bool>(type: "boolean", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_informacoes_nutricionais", x => x.id);
                    table.ForeignKey(
                        name: "fk_informacoes_nutricionais_produtos_produto_id",
                        column: x => x.produto_id,
                        principalSchema: "public",
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "produto_fotos",
                schema: "public",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    produto_id = table.Column<Guid>(type: "uuid", nullable: false),
                    caminho = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    legenda = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ordem = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<int>(type: "integer", nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_produto_fotos", x => x.id);
                    table.ForeignKey(
                        name: "fk_produto_fotos_produtos_produto_id",
                        column: x => x.produto_id,
                        principalSchema: "public",
                        principalTable: "produtos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_arquivos_midia_entidade",
                schema: "public",
                table: "arquivos_midia",
                columns: new[] { "entidade_tipo", "entidade_id" });

            migrationBuilder.CreateIndex(
                name: "ix_avaliacoes_conteudo_usuario",
                schema: "public",
                table: "avaliacoes_conteudo",
                columns: new[] { "conteudo_id", "usuario_id" });

            migrationBuilder.CreateIndex(
                name: "ix_enderecos_usuarios_usuario_id",
                schema: "public",
                table: "enderecos_usuarios",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_enderecos_usuarios_usuario_principal",
                schema: "public",
                table: "enderecos_usuarios",
                columns: new[] { "usuario_id", "principal" });

            migrationBuilder.CreateIndex(
                name: "ix_gramaturas_ativo",
                schema: "public",
                table: "gramaturas",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_gramaturas_produto_id",
                schema: "public",
                table: "gramaturas",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_idempotencias_expira_em",
                schema: "public",
                table: "idempotencias",
                column: "expira_em");

            migrationBuilder.CreateIndex(
                name: "ix_informacoes_nutricionais_produto_id",
                schema: "public",
                table: "informacoes_nutricionais",
                column: "produto_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_itens_pedido_pedido_id",
                schema: "public",
                table: "itens_pedido",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "ix_itens_pedido_produto_id",
                schema: "public",
                table: "itens_pedido",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_noticias_ativo",
                schema: "public",
                table: "noticias",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_noticias_slug",
                schema: "public",
                table: "noticias",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pagamentos_gateway_transaction_id",
                schema: "public",
                table: "pagamentos",
                column: "gateway_transaction_id",
                filter: "gateway_transaction_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_pagamentos_pedido_id",
                schema: "public",
                table: "pagamentos",
                column: "pedido_id");

            migrationBuilder.CreateIndex(
                name: "ix_parceiros_ativo",
                schema: "public",
                table: "parceiros",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_numero",
                schema: "public",
                table: "pedidos",
                column: "numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_status",
                schema: "public",
                table: "pedidos",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_pedidos_usuario_id",
                schema: "public",
                table: "pedidos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_produto_fotos_produto_id",
                schema: "public",
                table: "produto_fotos",
                column: "produto_id");

            migrationBuilder.CreateIndex(
                name: "ix_produtos_ativo",
                schema: "public",
                table: "produtos",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_produtos_deletado_em",
                schema: "public",
                table: "produtos",
                column: "deletado_em",
                filter: "deletado_em IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_produtos_sku",
                schema: "public",
                table: "produtos",
                column: "sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_receitas_ativo",
                schema: "public",
                table: "receitas",
                column: "ativo");

            migrationBuilder.CreateIndex(
                name: "ix_receitas_produto_relacionado_id",
                schema: "public",
                table: "receitas",
                column: "produto_relacionado_id");

            migrationBuilder.CreateIndex(
                name: "ix_receitas_slug",
                schema: "public",
                table: "receitas",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_token",
                schema: "public",
                table: "refresh_tokens",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refresh_tokens_usuario_id",
                schema: "public",
                table: "refresh_tokens",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_cpf",
                schema: "public",
                table: "usuarios",
                column: "cpf",
                unique: true,
                filter: "cpf IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_email",
                schema: "public",
                table: "usuarios",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_usuarios_papel",
                schema: "public",
                table: "usuarios",
                column: "papel");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "arquivos_midia",
                schema: "public");

            migrationBuilder.DropTable(
                name: "avaliacoes_conteudo",
                schema: "public");

            migrationBuilder.DropTable(
                name: "enderecos_usuarios",
                schema: "public");

            migrationBuilder.DropTable(
                name: "gramaturas",
                schema: "public");

            migrationBuilder.DropTable(
                name: "idempotencias",
                schema: "public");

            migrationBuilder.DropTable(
                name: "informacoes_nutricionais",
                schema: "public");

            migrationBuilder.DropTable(
                name: "itens_pedido",
                schema: "public");

            migrationBuilder.DropTable(
                name: "noticias",
                schema: "public");

            migrationBuilder.DropTable(
                name: "pagamentos",
                schema: "public");

            migrationBuilder.DropTable(
                name: "parceiros",
                schema: "public");

            migrationBuilder.DropTable(
                name: "produto_fotos",
                schema: "public");

            migrationBuilder.DropTable(
                name: "receitas",
                schema: "public");

            migrationBuilder.DropTable(
                name: "refresh_tokens",
                schema: "public");

            migrationBuilder.DropTable(
                name: "usuarios",
                schema: "public");

            migrationBuilder.DropTable(
                name: "pedidos",
                schema: "public");

            migrationBuilder.DropTable(
                name: "produtos",
                schema: "public");
        }
    }
}
