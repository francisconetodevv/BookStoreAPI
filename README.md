# BookStoreAPI

API REST para gerenciar um catálogo de livros (arquitetura MVC) desenvolvida em .NET 9 e C# 13.

## Tecnologias
- .NET 9
- C# 13
- ASP.NET Core (Controllers / MVC)
- Entity Framework Core (SQL Server)
- OpenAPI / Swagger (disponível em ambiente de desenvolvimento)

## Estrutura principal
- `BookStoreAPI\Program.cs` — bootstrap da aplicação (habilita OpenAPI em Development).
- `BookStoreAPI\Models\Context.cs` — DbContext do EF Core.
- `BookStoreAPI\Models\Product.cs` — entidade de exemplo (produtos/livros).
- `BookStoreAPI\Enums\BookCategoryEnum.cs` — enumeração de categorias de livro.
- Controllers em `BookStoreAPI\Controllers\` (rotas base: `/api/{controller}`).

## Requisitos
- .NET 9 SDK instalado
- SQL Server (local ou remoto)
- Visual Studio 2022 (ou CLI dotnet)

## Configuração (rápido)
1. Clone o repositório:
   - git clone https://github.com/francisconetodevv/BookStoreAPI

2. Configure a connection string
   - Abra `appsettings.json` e defina a chave `DataBaseConnection`. 

3. Criar/migrar o banco de dados (duas opções):

- CLI:
  - `dotnet ef migrations add InitialCreate --project BookStoreAPI`
  - `dotnet ef database update --project BookStoreAPI`

- Visual Studio (Package Manager Console):
  - Abra __Tools > NuGet Package Manager > Package Manager Console__
  - Execute:
    - `Add-Migration InitialCreate -Project BookStoreAPI`
    - `Update-Database -Project BookStoreAPI`

4. Executar
- Visual Studio: selecione o projeto `BookStoreAPI` como startup e execute __Debug > Start Debugging__ ou __Debug > Start Without Debugging__.
- CLI: dentro da pasta do projeto:
  - `dotnet run --project BookStoreAPI`

## OpenAPI / Swagger
Em ambiente de desenvolvimento o OpenAPI é mapeado conforme `Program.cs`. A UI estará disponível em:
- `https://localhost:{porta}/openapi` (quando `app.Environment.IsDevelopment()` for true)

## Endpoints (exemplos)
Padrão REST via controllers (ajuste conforme nomes reais de controllers):
- GET `/api/products` — listar
- GET `/api/products/{id}` — obter por id
- POST `/api/products` — criar
- PUT `/api/products/{id}` — atualizar
- DELETE `/api/products/{id}` — remover

Use o Swagger (OpenAPI) para inspecionar rotas e esquemas das requisições/respostas.

## Observações
- A aplicação utiliza EF Core + SQL Server. Ajuste a connection string conforme ambiente.
- Arquitetura: MVC (Controllers + Models + Views se necessário).
- Confira os models em `BookStoreAPI\Models` para detalhes das propriedades e validações.

## Contribuição
Abra um Pull Request no repositório remoto. Explique a mudança e rode as migrations/tests localmente antes de submeter.

## Licença e contato
- Licença: adicione um arquivo `LICENSE` conforme desejar.
- Contato: abra uma issue no repositório para perguntas ou bugs.