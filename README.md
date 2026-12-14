# TechStore Cloud — Clean Code, SOLID e Padrões de Projeto (.NET 8)

Evolução do projeto **TechStore Cloud** (Catálogo, Estoque e Vendas) desenvolvida para a disciplina de **Clean Code e Padrões de Projeto** (MIT Engenharia de Software com Tecnologia .NET — Instituto Infnet).

## Arquitetura em Camadas

- `src/TechStore.Domain` — Entidades ricas (`Produto`, `Venda`, `AlertaDeEstoque`), objetos de valor, regras de negócio, interfaces e estratégias de desconto (**Strategy** e **Factory Method**).
- `src/TechStore.Application` — Casos de uso, DTOs unificados, mapeadores e implementação de **Observer** (`PublicadorDeEstoqueBaixo`, `ObservadorDeAlertaEmBanco` e `ObservadorDeNotificacaoPush`).
- `src/TechStore.Infrastructure` — Persistência com Entity Framework Core (**Repository**), SQL Server / LocalDB e integração externa com a API de Push **ntfy.sh** (**Adapter**).
- `src/TechStore.Api` — Controllers REST enxutos, autenticação JWT, Swagger configurado com Bearer Token e `MiddlewareDeExcecoes` (`ProblemDetails`).
- `src/TechStore.UnitTests` — Suite de testes unitários com **xUnit** (21 testes cobrindo domínio, padrões GoF, serviços, adapter HTTP e autenticação).
- `src/TechStore.Web` — Frontend modularizado em ES Modules (login, gestão de catálogo, registro de vendas com desconto e painel de alertas de estoque crítico).

## Padrões de Projeto Implementados

- **Criacional — Factory Method:** `FabricaDeEstrategiaDeDesconto` resolve dinamicamente a estratégia de desconto sem `switch/if`.
- **Estrutural — Adapter:** `NtfyPushAdapter` implementa `INotificadorPush` para integrar com a API externa `ntfy.sh`.
- **Comportamental — Strategy:** `IEstrategiaDeDesconto` (`DescontoPadrao`, `DescontoPorCategoria`, `DescontoPorCupom`).
- **Comportamental — Observer:** `PublicadorDeEstoqueBaixo` notifica persistência de alerta e envio de Push sempre que `QuantidadeEstoque <= 10`.
- **Persistência — Repository:** `IRepositorioDeProduto`, `IRepositorioDeVenda` e `IRepositorioDeAlertaDeEstoque`.

## Como Executar Localmente (SQL Server LocalDB)

1. Certifique-se de ter o SDK do .NET 8+ e o SQL Server LocalDB instalados.
2. Execute os testes automatizados:
   ```powershell
   dotnet test src\TechStore.sln
   ```
3. Inicie a API (as migrações do EF Core são aplicadas automaticamente no startup):
   ```powershell
   dotnet run --project src\TechStore.Api
   ```
4. Acesse o Swagger em `http://localhost:5100/swagger` ou `https://localhost:7100/swagger`.
5. Autentique-se em `POST /api/autenticacao/login` com um dos usuários padrão:
   - `admin` / `TechStore@2026` (`Administrador`)
   - `estoque` / `Estoque@2026` (`AnalistaDeEstoque`)
   - `vendedor` / `Vendas@2026` (`Vendedor`)
6. Para acompanhar notificações Push em tempo real, abra `https://ntfy.sh/techstore-estoque-moises` (configurável em `NotificacaoPush:Topico` no `appsettings.Development.json`).
