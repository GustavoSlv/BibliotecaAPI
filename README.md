# 📚 BibliotecaAPI

API REST desenvolvida em **C# e ASP.NET Core 8** para gerenciamento de livros, autores e usuários, com **SQL Server**, **Entity Framework Core**, autenticação **JWT** e exportação para **Excel**.

Projeto pessoal de estudos e portfólio, com uma interface separada, a **BibliotecaWeb**, desenvolvida em HTML, CSS e JavaScript.

## 🚀 Funcionalidades

- CRUD de **livros** e **autores**, com relacionamento de um autor para vários livros.
- Consulta de livros por ID; filtros por título, ano inicial/final, ID e nome do autor; ordenação por título, ano ou autor; paginação.
- Consulta de autores por ID, filtro por nome e paginação.
- Validação da existência de um autor antes de vincular um livro e bloqueio da exclusão de autores que possuem livros associados.
- Cadastro e login de usuários com **ASP.NET Core Identity**.
- Emissão e validação de **tokens JWT**, com roles `User` e `Admin`.
- Exportação de livros e autores para planilhas `.xlsx` usando **ClosedXML**.
- Documentação interativa com **Swagger**, incluindo autenticação Bearer.

### 🔐 Permissões

| Operação | Acesso |
|---|---|
| Consultar livros e autores (`GET`) | Público |
| Exportar livros e autores (`GET /exportar`) | Público |
| Registrar usuário e fazer login | Público |
| Cadastrar, atualizar ou excluir livros e autores | Somente `Admin` |
| Excluir livros de um determinado autor | Somente `Admin` |

> O cadastro público cria usuários com a role **`User`**. A API cria as roles `User` e `Admin` automaticamente na inicialização, mas **não promove usuários a administradores automaticamente**. A atribuição de `Admin` deve ser feita de forma controlada pelo responsável pelo ambiente.

## 🛠️ Tecnologias

- **C# / .NET 8 / ASP.NET Core Web API**
- **Entity Framework Core 8** e **SQL Server**
- **ASP.NET Core Identity** e **JWT Bearer**
- **LINQ**, DTOs, Services e injeção de dependência
- **ClosedXML 0.105.1** para arquivos Excel
- **Swagger / Swashbuckle** para documentação
- **Git e GitHub** para versionamento

## 🔗 Endpoints

### Livros

| Método | Rota | Função |
|---|---|---|
| `GET` | `/api/Livros` | Listar, pesquisar, ordenar e paginar livros |
| `GET` | `/api/Livros/{id}` | Buscar livro por ID |
| `GET` | `/api/Livros/exportar` | Baixar Excel de livros |
| `POST` | `/api/Livros` | Cadastrar livro (`Admin`) |
| `PUT` | `/api/Livros/{id}` | Atualizar livro (`Admin`) |
| `DELETE` | `/api/Livros/{id}` | Excluir livro (`Admin`) |
| `DELETE` | `/api/Livros/autor/{idAutor}` | Excluir livros de um autor (`Admin`) |

### Autores

| Método | Rota | Função |
|---|---|---|
| `GET` | `/api/Autores` | Listar e filtrar autores, com paginação |
| `GET` | `/api/Autores/{id}` | Buscar autor por ID |
| `GET` | `/api/Autores/exportar` | Baixar Excel de autores |
| `POST` | `/api/Autores` | Cadastrar autor (`Admin`) |
| `PUT` | `/api/Autores/{id}` | Atualizar autor (`Admin`) |
| `DELETE` | `/api/Autores/{id}` | Excluir autor (`Admin`) |

### Autenticação

| Método | Rota | Função |
|---|---|---|
| `POST` | `/api/Auth/register` | Registrar usuário com role `User` |
| `POST` | `/api/Auth/login` | Autenticar e retornar token JWT e expiração |

## 🔎 Exemplos de consultas

```http
GET /api/Livros?AutorNome=Machado&PageNumber=1&PageSize=10
GET /api/Livros?AnoInicial=2000&AnoFinal=2010
GET /api/Livros?OrderBy=titulo&Direcao=desc
GET /api/Autores?Nome=Clarice&PageNumber=1&PageSize=10
GET /api/Livros/exportar?AutorNome=Machado
```

**Parâmetros de livros:** `Titulo`, `AnoInicial`, `AnoFinal`, `AutorId`, `AutorNome`, `OrderBy` (`titulo`, `ano` ou `autor`), `Direcao` (`asc` ou `desc`), `PageNumber` e `PageSize`.

**Parâmetros de autores:** `Nome`, `Direcao`, `PageNumber` e `PageSize`. Observe que, na implementação atual, a listagem de autores é ordenada por **ID**, independentemente de `Direcao`.

**Paginação:** `PageNumber` começa em 1; `PageSize` tem valor padrão 10 e aceita de 1 a 20.

**Intervalo de anos:** `AnoInicial` e `AnoFinal` aceitam valores de **1900 a 2100**, conforme as validações atuais do DTO. O ano inicial não pode ser maior que o final. Obras mais antigas podem ser consultadas por outros filtros, mas não por anos anteriores a 1900 sem ajustar a validação.

**Exportação:** a exportação de livros utiliza a consulta filtrada sem paginação. Na **versão atual enviada do código**, a exportação de autores ainda aplica `Skip`/`Take` com `PageNumber` e `PageSize`; portanto, exporta somente a página selecionada. Esse comportamento pode ser ajustado no `AutoresService`.

## ⚙️ Como executar localmente

### 1. Pré-requisitos

- **.NET SDK 8**
- **SQL Server** (instância local ou acessível)
- Visual Studio ou outro editor para .NET
- Ferramenta `dotnet-ef`, caso utilize as migrations pelo terminal

### 2. Clonar o repositório

```bash
git clone https://github.com/GustavoSlv/BibliotecaAPI.git
cd BibliotecaAPI/BibliotecaAPI
```

Os comandos seguintes devem ser executados **na pasta que contém `BibliotecaAPI.csproj`**.

### 3. Criar o `appsettings.Development.json`

Na mesma pasta do `BibliotecaAPI.csproj`, crie o arquivo **`appsettings.Development.json`**. Ele é necessário neste projeto porque as configurações de banco de dados e JWT não estão no `appsettings.json` básico.

Exemplo de estrutura com autenticação SQL Server:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SEU_SERVIDOR;Database=BibliotecaAPI;User Id=SEU_USUARIO;Password=SUA_SENHA;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Issuer": "BibliotecaAPI",
    "Audience": "BibliotecaAPI",
    "ExpirationMinutes": 60
  }
}
```

Substitua `SEU_SERVIDOR`, `SEU_USUARIO` e `SUA_SENHA` pelos dados do seu ambiente. Caso utilize autenticação integrada do Windows, uma alternativa para a Connection String é:

```text
Server=SEU_SERVIDOR;Database=BibliotecaAPI;Trusted_Connection=True;TrustServerCertificate=True;
```

> **Segurança:** evite deixar senhas reais nesse arquivo. Como ele está incluído no `.gitignore`, pode ser usado para desenvolvimento local; entretanto, a opção preferível é guardar também a Connection String no **User Secrets**. Nunca publique configurações reais, tokens ou credenciais.

### 4. Configurar a chave JWT

O `Program.cs` lê `Jwt:SecretKey` e usa `Convert.FromBase64String(...)`. Portanto, a chave **precisa ser uma string Base64 válida**, gerada a partir de bytes aleatórios (por exemplo, 32 bytes).

No **PowerShell**, gere uma chave para seu ambiente local:

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
[Convert]::ToBase64String($bytes)
```

Copie somente o valor gerado. Na pasta do `.csproj`, configure-o com **User Secrets**:

```bash
dotnet user-secrets set "Jwt:SecretKey" "COLE_AQUI_A_CHAVE_BASE64"
```

O projeto **já possui `UserSecretsId` no `.csproj`**, portanto não é necessário executar `dotnet user-secrets init`. O valor será lido automaticamente no ambiente **Development**.

Caso prefira, você também pode acrescentar `"SecretKey": "SUA_CHAVE_BASE64"` dentro do objeto `Jwt` no `appsettings.Development.json`, mas **não envie esse arquivo para o GitHub**.

### 5. Criar as tabelas com migrations

Caso ainda não tenha a ferramenta do EF Core, instale uma versão **8.x** compatível com o projeto:

```bash
dotnet tool install --global dotnet-ef --version 8.0.20
```

Depois, aplique as migrations já existentes:

```bash
dotnet ef database update
```

No **Console do Gerenciador de Pacotes** do Visual Studio, a operação equivalente é:

```powershell
Update-Database
```

> Não é necessário executar `Add-Migration` para instalar o projeto: as migrations já estão incluídas no repositório. Use esse comando apenas quando modificar os modelos ou o contexto.

### 6. Iniciar a API

Execute a aplicação com o perfil HTTPS configurado no projeto:

```bash
dotnet run --launch-profile https
```

No perfil de desenvolvimento enviado, a API utiliza **`https://localhost:7002`** e o Swagger fica em:

```text
https://localhost:7002/swagger
```

A porta pode ser alterada no arquivo `Properties/launchSettings.json`.

Se necessário, confie no certificado HTTPS local com:

```bash
dotnet dev-certs https --trust
```

### 7. Testar autenticação e permissões

1. Faça um `POST /api/Auth/register` para registrar um usuário.
2. Faça um `POST /api/Auth/login` para obter o JWT.
3. No Swagger, clique em **Authorize** e informe o token.
4. Teste as consultas públicas. Para executar `POST`, `PUT` ou `DELETE` de livros/autores, o usuário deve possuir a role `Admin`.

Um usuário comum recebe **403 Forbidden** ao tentar operações restritas; sem autenticação válida, essas operações retornam **401 Unauthorized**.

### 8. Integração com a BibliotecaWeb

O CORS da API permite chamadas a partir de:

- `http://127.0.0.1:5500`
- `http://localhost:5500`

Ao executar a interface com o Live Server, utilize uma dessas origens e mantenha a URL de API configurada no JavaScript de acordo com o endereço em que o back-end está rodando.

## 👨‍💻 Sobre o projeto

Projeto de estudo e portfólio para consolidar conhecimentos em desenvolvimento back-end com **C# e .NET**, incluindo APIs REST, SQL Server, EF Core, Identity, JWT, consultas LINQ, paginação e exportação de dados.

**Desenvolvedor:** Gustavo Silva  
**GitHub:** [GustavoSlv](https://github.com/GustavoSlv)
