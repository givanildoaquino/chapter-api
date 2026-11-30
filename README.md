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

Assim que subir, a interface do Swagger estará disponível em `https://localhost:5001/swagger`.

## Testando a Autenticação

As rotas de leitura (`GET`) são públicas, mas para cadastrar, editar ou excluir livros é preciso estar autenticado:

1. Faça uma requisição `POST` em `/api/Login` enviando as credenciais de teste criadas pelo script SQL:

```json
{
  "email": "email@sp.br",
  "senha": "1234"
}
```

2. Copie o valor do `token` gerado na resposta (ele tem validade de 2 horas).
3. No Swagger, clique no botão **Authorize** no topo da página, cole apenas o token e confirme.

## Rotas Principais

| Método | Rota | Descrição | Auth |
| --- | --- | --- | --- |
| POST | `/api/Login` | Autentica o usuário e retorna o JWT | Não |
| GET | `/api/Livros` | Retorna todos os livros cadastrados | Não |
| GET | `/api/Livros/{id}` | Busca um livro específico pelo ID | Não |
| POST | `/api/Livros` | Cadastra um novo livro | Sim |
| PUT | `/api/Livros/{id}` | Atualiza os dados de um livro existente | Sim |
| DELETE | `/api/Livros/{id}` | Remove um livro pelo ID | Sim |

**Exemplo de payload para `POST` e `PUT`:**

```json
{
  "titulo": "Dom Casmurro",
  "quantidadePaginas": 256,
  "disponivel": true
}
```

## Respostas da API

* `200` – consulta ou atualização feita com sucesso
* `201` – livro cadastrado
* `204` – livro excluído
* `400` – dados inválidos (ex: título vazio)
* `401` – sem token, token inválido ou login incorreto
* `404` – livro não encontrado
* `500` – erro interno no servidor

> **Nota:** As credenciais do usuário padrão e a chave secreta do JWT configurada no `appsettings.json` são estritamente para ambiente de estudo e testes locais.
