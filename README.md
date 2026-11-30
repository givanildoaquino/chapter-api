# Chapter API

API REST desenvolvida em ASP.NET Core (.NET 8) para o gerenciamento de livros do sistema Chapter. O projeto foi construído durante a unidade de Desenvolvimento de APIs do SENAI, aplicando arquitetura em camadas, Entity Framework Core com SQL Server, autenticação via JWT e documentação com Swagger.

Desenvolvido por **Givanildo Aquino**.

## Tecnologias e Padrões

* .NET 8 / ASP.NET Core Web API
* Entity Framework Core + SQL Server
* Autenticação JWT (Bearer Token)
* Swagger (OpenAPI)
* Arquitetura em camadas (Controllers, Repositories, Interfaces, Models, ViewModels e Contexts)

## Organização das Pastas

* `db.sql`: script de criação do banco, tabelas e carga inicial de dados.
* `ChapterApi/Controllers`: endpoints da API (`LoginController` e `LivrosController`).
* `ChapterApi/Contexts`: contexto de conexão do EF Core (`ChapterContext`).
* `ChapterApi/Interfaces` e `Repositories`: contratos e implementação de acesso aos dados.
* `ChapterApi/Models` e `ViewModels`: entidades do banco e objetos de transferência para login.

## Como rodar o projeto

1. **Banco de dados:** Abra o `db.sql` no SSMS (ou Azure Data Studio) e execute o script. Ele vai criar o banco `Chapter`, as tabelas `Livros` e `Usuarios` e já inserir alguns registros para teste.
2. **String de conexão:** Verifique o arquivo `ChapterApi/appsettings.json` e ajuste o nome do servidor SQL caso sua instância local não seja a padrão (ex: `.\SQLEXPRESS`).
3. **Execução:** Abra o `ChapterApi.csproj` no Visual Studio e rode com **F5**, ou execute via terminal dentro da pasta `ChapterApi`:

```bash
dotnet restore
dotnet run
```

4. **Swagger:** Com a API rodando, acesse `https://localhost:5001/swagger`.

## Autenticação

As rotas de cadastro, alteração e exclusão são protegidas por token JWT. Para usá-las:

1. Faça login em `POST /api/Login` com o usuário de teste criado pelo `db.sql`:

```json
{ "email": "email@sp.br", "senha": "1234" }
```

2. Copie o `token` da resposta.
3. No Swagger, clique em **Authorize** e cole o token.

O token vale por 2 horas.

## Endpoints

| Método | Rota | O que faz | Precisa de token? |
|--------|------|-----------|-------------------|
| POST | `/api/Login` | Gera o token JWT | Não |
| GET | `/api/Livros` | Lista todos os livros | Não |
| GET | `/api/Livros/{id}` | Busca um livro pelo ID | Não |
| POST | `/api/Livros` | Cadastra um livro | Sim |
| PUT | `/api/Livros/{id}` | Atualiza um livro | Sim |
| DELETE | `/api/Livros/{id}` | Exclui um livro | Sim |

Exemplo de corpo para POST e PUT:

```json
{ "titulo": "Dom Casmurro", "quantidadePaginas": 256, "disponivel": true }
```

## Respostas da API

* `200` – consulta ou atualização feita com sucesso
* `201` – livro cadastrado
* `204` – livro excluído
* `400` – dados inválidos (ex: título vazio)
* `401` – sem token, token inválido ou login incorreto
* `404` – livro não encontrado
* `500` – erro interno no servidor

> A chave JWT e o usuário de teste são apenas para fins de estudo.
