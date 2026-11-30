# Chapter API

**Autor:** Givanildo Aquino — SENAI, Desenvolvimento de APIs

API RESTful em **ASP.NET Core (.NET 8)** para gerenciamento de livros do aplicativo Chapter, com **Entity Framework Core**, **SQL Server**, autenticação **JWT** e documentação **Swagger**. Arquitetura em camadas (Controllers, Interfaces, Repositories, Models, ViewModels e Contexts).

## Estrutura

```
chapter-api/
├── db.sql                      # Script do banco de dados
├── README.md
└── ChapterApi/
    ├── ChapterApi.csproj
    ├── Program.cs
    ├── Startup.cs
    ├── appsettings.json
    ├── Controllers/            # LoginController, LivrosController
    ├── Contexts/               # ChapterContext
    ├── Interfaces/             # ILivroRepository, IUsuarioRepository
    ├── Repositories/           # LivroRepository, UsuarioRepository
    ├── Models/                 # Livro, Usuario
    └── ViewModels/             # LoginViewModel
```

## Pré-requisitos

- Visual Studio (com a carga de trabalho ASP.NET e desenvolvimento web) e .NET 8 SDK
- SQL Server e SSMS ou Azure Data Studio
- Insomnia ou Postman (opcional)

## Como executar

1. Execute o `db.sql` no SQL Server. Ele cria o banco `Chapter`, as tabelas `Livros` e `Usuarios` e dados de exemplo.
2. Em `ChapterApi/appsettings.json`, ajuste o `Server` da conexão se necessário (por exemplo `.\SQLEXPRESS`).
3. Abra `ChapterApi/ChapterApi.csproj` no Visual Studio e pressione **F5**. Ou, no terminal, dentro da pasta `ChapterApi`:
   ```bash
   dotnet restore
   dotnet run
   ```
4. O Swagger abre em `https://localhost:5001/swagger`.

## Autenticação

1. Chame `POST /api/Login` com:
   ```json
   { "email": "email@sp.br", "senha": "1234" }
   ```
2. Copie o `token` retornado.
3. No Swagger, clique em **Authorize** e cole apenas o token.

O token vale por 2 horas. Os endpoints de escrita exigem o token.

## Endpoints

| Método | Rota               | Descrição              | Autenticação |
|--------|--------------------|------------------------|--------------|
| POST   | `/api/Login`       | Gera o token JWT       | Não          |
| GET    | `/api/Livros`      | Lista os livros        | Não          |
| GET    | `/api/Livros/{id}` | Busca um livro pelo ID | Não          |
| POST   | `/api/Livros`      | Cadastra um livro      | Sim          |
| PUT    | `/api/Livros/{id}` | Atualiza um livro      | Sim          |
| DELETE | `/api/Livros/{id}` | Exclui um livro        | Sim          |

Exemplo de corpo para POST e PUT:

```json
{ "titulo": "Dom Casmurro", "quantidadePaginas": 256, "disponivel": true }
```

## Códigos de resposta

| Código | Situação                                       |
|--------|------------------------------------------------|
| 200    | Consulta ou atualização realizada              |
| 201    | Livro cadastrado                               |
| 204    | Livro excluído                                 |
| 400    | Dados inválidos                                |
| 401    | Token ausente ou inválido, ou login incorreto  |
| 404    | Livro não encontrado                           |
| 500    | Erro interno                                   |

## Observações

A chave JWT e o usuário de teste servem apenas para fins didáticos.
