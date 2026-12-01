# API Chapter — gerenciamento de livros

API REST para gerenciar o catálogo de livros do aplicativo Chapter. A solução separa domínio, serviços de aplicação, persistência em SQL Server e controladores HTTP.

## Requisitos

- SDK do .NET 10
- SQL Server ou SQL Server LocalDB
- SQL Server Management Studio (SSMS) ou Azure Data Studio

A atividade menciona o Visual Studio 2019, que não oferece suporte ao destino .NET 10 usado neste projeto. Use o Visual Studio 2026 (18.0 ou posterior) ou a CLI do .NET. O .NET 10 é uma versão LTS com suporte até novembro de 2028.

## Banco de dados

Abra o arquivo db.sql no SSMS ou Azure Data Studio e execute-o. O script cria o banco ChapterDb e as tabelas Users e Books. A connection string padrão usa o SQL Server LocalDB. Para usar outra instância, configure ConnectionStrings:ChapterDatabase em User Secrets ou em uma variável de ambiente.

## Segredos locais

Na pasta Chapter, configure uma chave aleatória com pelo menos 32 bytes UTF-8:

- dotnet user-secrets set "Jwt:SigningKey" "substitua-por-uma-chave-aleatoria-com-32-bytes-ou-mais" --project src/Chapter.Api

Para criar um administrador na inicialização, configure também:

- dotnet user-secrets set "SeedAdmin:Email" "admin@example.com" --project src/Chapter.Api
- dotnet user-secrets set "SeedAdmin:Password" "use-uma-senha-unica-com-pelo-menos-12-caracteres" --project src/Chapter.Api

Não inclua esses valores no controle de versão. O administrador só é criado se o e-mail ainda não existir no banco.

## Executar

Na pasta Chapter, restaure os pacotes e inicie a API:

- dotnet restore Chapter.sln
- dotnet run --project src/Chapter.Api

O perfil Development inicia a aplicação em http://localhost:5050 e disponibiliza a interface do Swagger em /swagger. Cadastre um usuário em POST /api/auth/register ou autentique-se em POST /api/auth/login. Envie o token retornado como Bearer token nas rotas protegidas. Entre com as credenciais do administrador configurado para chamar DELETE.

## Endpoints

| Método | Rota | Acesso | Resultado |
| --- | --- | --- | --- |
| POST | /api/auth/register | Público | Cria usuário e retorna JWT |
| POST | /api/auth/login | Público | Autentica usuário e retorna JWT |
| GET | /api/books | Público | Lista livros |
| GET | /api/books/{id} | Público | Consulta um livro |
| POST | /api/books | Autenticado | Cadastra livro |
| PUT | /api/books/{id} | Autenticado | Substitui os campos editáveis |
| PATCH | /api/books/{id} | Autenticado | Atualiza os campos enviados |
| DELETE | /api/books/{id} | Administrador | Exclui livro |

Os campos do livro são title e author (obrigatórios), ISBN, genre, description e publishedYear. O ISBN é opcional e único quando informado. No PATCH, campos ausentes ou nulos são ignorados; envie uma string vazia para limpar um campo de texto opcional.

## Exemplos de requisição

Cadastre um usuário com POST /api/auth/register:

    {
      "email": "reader@example.com",
      "password": "A-unique-password-123"
    }

Cadastre um livro com POST /api/books usando o token retornado pelo cadastro ou login:

    {
      "title": "The Example Book",
      "author": "A. Writer",
      "isbn": "9781234567890",
      "genre": "Fiction",
      "description": "A sample entry.",
      "publishedYear": 2024
    }

Atualize apenas o gênero com PATCH /api/books/{id}:

    {
      "genre": "Literary fiction"
    }

## Respostas e segurança

- 200 OK: consulta, atualização ou login concluído.
- 201 Created: usuário ou livro cadastrado.
- 204 No Content: livro excluído.
- 400 Bad Request: dados inválidos.
- 401 Unauthorized: token ausente ou inválido, ou credenciais incorretas.
- 403 Forbidden: usuário autenticado sem a função Admin.
- 404 Not Found: livro não encontrado.
- 409 Conflict: e-mail ou ISBN duplicado.
- 500 Internal Server Error: erro inesperado; a resposta inclui um trace ID.

As senhas são protegidas pelo hasher do ASP.NET Core Identity. Os JWTs usam HMAC-SHA256 e expiram em 60 minutos. O cadastro público sempre cria usuários comuns. Apenas o administrador configurado pode excluir livros.
