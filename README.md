# OrçaFácil – Backend

API para **criar orçamentos em folha A4** e **acompanhar o status** de cada um (Pendente, Fechado, Não respondido, Recusado).

**Stack:** C# · .NET 10 · ASP.NET Core MVC · EF Core + Npgsql · PostgreSQL · Serilog · Swagger · xUnit

> Projeto em construção. Só o backend está neste repositório.

## Status

- [x] Solution (API + testes), conexão com PostgreSQL, 8 entidades e migration inicial
- [x] `GET /health`, Swagger, Serilog, CORS configurável
- [x] CI no GitHub (build + testes a cada pull request)
- [ ] Cadastro e login (JWT)
- [ ] Layouts (upload de imagem A4)
- [ ] Orçamentos (criar, calcular, editar)
- [ ] Acompanhamento (filtros, status, histórico)
- [ ] Deploy (Render + Neon)

## Como rodar

```bash
# 1. PostgreSQL local
docker run --name orcafacil-db -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=OrcaFacilDB -p 5432:5432 -d postgres:16

# 2. Connection string (fica fora do Git)
cd backend/OrcaFacil.Api
dotnet user-secrets set "ConnectionStrings:AppDbContext" "Host=localhost;Port=5432;Database=OrcaFacilDB;Username=postgres;Password=postgres"

# 3. Criar as tabelas e rodar
dotnet ef database update
dotnet run
```

Swagger: <http://localhost:5068/swagger> · Health: <http://localhost:5068/health>
Testes: `dotnet test backend/OrcaFacil.Tests/OrcaFacil.Tests.csproj`

## Estrutura

```
backend/
├── OrcaFacil.Api/
│   ├── Controllers/       # recebem e respondem (sem regra de negócio)
│   ├── Models/Entities/   # classes das tabelas
│   ├── Infrastructure/    # AppDbContext e mapeamento
│   └── Migrations/
└── OrcaFacil.Tests/
```

Previstas: `Services/` (regras de negócio), `Models/Dtos/`, `Validators/`, `Middlewares/`, `Storage/`.

## Banco de dados

| Tabela | Função |
|---|---|
| `users` | Acesso: nome, e-mail, hash da senha |
| `refresh_tokens` | Renovação da sessão |
| `stored_files` | Imagens enviadas |
| `layouts` | Fundos A4 (do sistema ou do usuário) |
| `budgets` | Orçamentos |
| `budget_items` | Itens de cada orçamento |
| `budget_status_history` | Mudanças de status |
| `budget_number_sequences` | Último número de orçamento por usuário |

Tudo pertence a um usuário e é apagado em cascata com ele. Orçamento apaga seus itens e histórico. Apagar um layout mantém os orçamentos, só sem o layout.

## Regras principais

- O total é calculado no servidor: Σ(quantidade × valor) − desconto, com 2 casas.
- Numeração sequencial por usuário, nunca reutilizada.
- Dados da empresa e do cliente são copiados para o orçamento ao salvar.
- Um usuário nunca acessa dados de outro.
- Layout: PNG ou JPG, até 5 MB, proporção A4.

## Segurança

Chaves e connection string ficam em `user-secrets` ou variáveis de ambiente, nunca no Git.
