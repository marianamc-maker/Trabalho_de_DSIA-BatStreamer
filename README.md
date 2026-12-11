
# BatArchive

> O arquivo cinematográfico do Cavaleiro das Trevas.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![CSharp](https://img.shields.io/badge/C%23-Language-239120)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-336791)
![ASP.NET](https://img.shields.io/badge/ASP.NET-Core%20MVC-512BD4)
![REST](https://img.shields.io/badge/API-REST-FACC15)

---

## 1. Identificação acadêmica

- **Instituição:** Centro Universitário de Patos de Minas — UNIPAM
- **Curso:** Sistemas de Informação
- **Disciplina:** Desenvolvimento em C# e .NET Core
- **Discente:** Mariana Marins Cândido
- **Ano:** 2026

---

## 2. Sobre o projeto

O BatArchive é um sistema web desenvolvido para o gerenciamento
de filmes e sagas cinematográficas do Batman.

O sistema permite cadastrar, consultar, editar e excluir sagas
e filmes, mantendo o relacionamento entre os registros e
garantindo a consistência das informações por meio de regras
de negócio.

O projeto disponibiliza duas formas de interação:

- Interface Web desenvolvida com ASP.NET Core MVC e Razor.
- API REST documentada e testável por meio do Swagger.

Ambas utilizam a mesma camada de serviços e o mesmo banco
de dados PostgreSQL.

O projeto possui finalidade exclusivamente acadêmica,
não sendo um produto oficial da DC Comics.

---

## Interface do sistema

### Página inicial

![Página inicial](docs/screenshots/home.png)

### Gerenciamento de sagas

![Gerenciamento de sagas](docs/screenshots/sagas.png)

### Catálogo de filmes

![Catálogo de filmes](docs/screenshots/filmes.png)

### API REST e Swagger

![Swagger](docs/screenshots/swagger.png)


## 3. Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem de programação |
| .NET 8 | Plataforma de desenvolvimento |
| ASP.NET Core MVC | Desenvolvimento da aplicação web |
| Razor | Construção das páginas dinâmicas |
| Entity Framework Core | Mapeamento objeto-relacional |
| PostgreSQL | Banco de dados relacional |
| Npgsql | Integração entre EF Core e PostgreSQL |
| Swagger / OpenAPI | Documentação e testes da API |
| Bootstrap | Estrutura visual e responsividade |
| HTML e CSS | Personalização da interface |
| Git e GitHub | Controle de versão |

---

## 4. Arquitetura do projeto

O projeto utiliza uma arquitetura em quatro camadas,
promovendo a separação de responsabilidades, organização,
manutenibilidade e reutilização de código.

### BatArchive.Domain

Responsável pela definição dos elementos centrais do domínio.

Contém:

- Entidades Saga e Filme.
- Interfaces dos repositórios.
- Exceção personalizada BusinessException.

Essa camada não possui dependência das demais camadas.

### BatArchive.Infrastructure

Responsável pelo acesso e persistência dos dados.

Contém:

- AppDbContext.
- Mapeamentos utilizando Fluent API.
- Implementação do Repository Pattern.
- Repositórios específicos de Saga e Filme.
- Migrations do Entity Framework Core.
- Integração com PostgreSQL.

### BatArchive.Application

Responsável pela lógica e pelas regras de negócio.

Contém:

- SagaService.
- FilmeService.
- Validações de negócio.
- Tratamento de inconsistências nos cadastros.

### BatArchive.Web

Responsável pela apresentação e comunicação com o usuário.

Contém:

- Controllers MVC.
- Controller da API REST.
- Views Razor.
- DTOs de entrada e saída.
- Configuração da injeção de dependência.
- Documentação Swagger.
- Arquivos estáticos da interface.

### Diagrama de dependências

```mermaid
graph TD
    Web[BatArchive.Web]
    Application[BatArchive.Application]
    Infrastructure[BatArchive.Infrastructure]
    Domain[BatArchive.Domain]
    Database[(PostgreSQL)]

    Web --> Application
    Web --> Infrastructure
    Application --> Domain
    Infrastructure --> Domain
    Infrastructure --> Database
```

---

## 5. Estrutura de diretórios

```text
BatArchive/
├── BatArchive.Domain/
│   ├── Entities/
│   ├── Interfaces/
│   └── Exceptions/
│
├── BatArchive.Infrastructure/
│   ├── Context/
│   ├── Mappings/
│   ├── Repositories/
│   └── Migrations/
│
├── BatArchive.Application/
│   └── Services/
│
├── BatArchive.Web/
│   ├── Controllers/
│   │   └── Api/
│   ├── DTOs/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── BatArchive.sln
├── .gitignore
└── README.md
```

---

## 6. Modelagem do domínio

O sistema possui duas entidades principais, relacionadas
por meio de uma associação de um para muitos (1:N).

Uma saga pode possuir vários filmes, enquanto cada filme
pertence obrigatoriamente a uma saga.

### Entidade Saga

| Propriedade | Tipo | Descrição |
|---|---|---|
| Id | int | Chave primária |
| Nome | string | Nome da saga |
| Descricao | string | Descrição da saga |
| AnoInicio | int | Ano de início da saga |
| AtorInicial | string | Primeiro ator da saga |

### Entidade Filme

| Propriedade | Tipo | Descrição |
|---|---|---|
| Id | int | Chave primária |
| Titulo | string | Título do filme |
| AnoLancamento | int | Ano de lançamento |
| DuracaoMinutos | int | Duração em minutos |
| Diretor | string | Diretor do filme |
| SagaId | int | Chave estrangeira |

As entidades também possuem propriedades de navegação
utilizadas pelo Entity Framework Core.

### Diagrama entidade-relacionamento

```mermaid
erDiagram
    SAGAS ||--o{ FILMES : possui

    SAGAS {
        int Id PK
        string Nome
        string Descricao
        int AnoInicio
        string AtorInicial
    }

    FILMES {
        int Id PK
        string Titulo
        int AnoLancamento
        int DuracaoMinutos
        string Diretor
        int SagaId FK
    }
```

---

## 7. Regras de negócio

As regras de negócio são implementadas na camada Application,
permitindo que sejam compartilhadas entre o MVC e a API REST.

| Código | Regra |
|---|---|
| RN01 | Uma saga não pode ser excluída enquanto possuir filmes vinculados. |
| RN02 | A duração de um filme deve ser superior a zero. |
| RN03 | O ano de lançamento de um filme não pode ser anterior ao início da saga. |
| RN04 | Não é permitido cadastrar filmes com o mesmo título, ano e saga. |
| RN05 | O ano de início de uma saga não pode ser alterado para uma data posterior ao lançamento de um filme vinculado. |

O sistema também realiza validações complementares:

- Preenchimento dos campos obrigatórios.
- Limites de caracteres dos campos textuais.
- Verificação da existência da saga informada.
- Validação do ano de início da saga.
- Verificação da existência dos registros consultados.

As violações das regras de negócio são tratadas por meio
da exceção personalizada BusinessException.

---

## 8. Funcionalidades da interface MVC

### Gerenciamento de sagas

- Cadastro de sagas.
- Listagem de sagas.
- Consulta de detalhes.
- Edição de informações.
- Exclusão de registros.
- Bloqueio da exclusão de sagas com filmes vinculados.

### Gerenciamento de filmes

- Cadastro de filmes.
- Listagem de filmes.
- Consulta de detalhes.
- Edição de informações.
- Exclusão de registros.
- Seleção da saga por meio de SelectList.
- Exibição do nome da saga utilizando Include.
- Validação das regras de negócio.

As páginas utilizam Razor Views, Tag Helpers, Partial Views
e mensagens de validação.

A interface possui identidade visual inspirada no Batman,
utilizando uma paleta de cores predominantemente preta,
cinza e amarela.

---

## 9. API REST

A API REST disponibiliza operações para gerenciamento
da entidade Filme.

### Endpoints disponíveis

| Método | Endpoint | Descrição |
|---|---|---|
| GET | /api/filmes | Lista todos os filmes |
| GET | /api/filmes/{id} | Consulta um filme pelo ID |
| POST | /api/filmes | Cadastra um novo filme |
| PUT | /api/filmes/{id} | Atualiza um filme existente |
| DELETE | /api/filmes/{id} | Exclui um filme |

### Códigos de resposta HTTP

| Código | Significado |
|---|---|
| 200 OK | Consulta ou atualização realizada |
| 201 Created | Registro criado com sucesso |
| 204 No Content | Registro excluído com sucesso |
| 400 Bad Request | Dados inválidos ou violação de regra de negócio |
| 404 Not Found | Registro não encontrado |

### Exemplo de POST

Endpoint:

```http
POST /api/filmes
Content-Type: application/json
```

Corpo da requisição:

```json
{
  "titulo": "Batman Begins",
  "anoLancamento": 2005,
  "duracaoMinutos": 140,
  "diretor": "Christopher Nolan",
  "sagaId": 1
}
```

Resposta esperada: `201 Created`.

### Exemplo de PUT

Endpoint:

```http
PUT /api/filmes/1
Content-Type: application/json
```

Corpo da requisição:

```json
{
  "titulo": "Batman Begins",
  "anoLancamento": 2005,
  "duracaoMinutos": 140,
  "diretor": "Christopher Nolan",
  "sagaId": 1
}
```

Resposta esperada: `200 OK`.

### Exemplo de resposta GET

```json
{
  "id": 1,
  "titulo": "Batman Begins",
  "anoLancamento": 2005,
  "duracaoMinutos": 140,
  "diretor": "Christopher Nolan",
  "sagaId": 1,
  "sagaNome": "Trilogia do Cavaleiro das Trevas"
}
```

### Exemplo de erro de negócio

Ao informar uma duração igual a zero, a API retorna
o código `400 Bad Request`.

```json
{
  "mensagem": "A duração do filme deve ser maior que zero."
}
```

Os identificadores utilizados nos exemplos são ilustrativos.
É necessário cadastrar previamente uma saga e utilizar
um identificador existente no banco de dados.

---

## 10. Pré-requisitos

Para executar o projeto localmente, é necessário possuir:

- .NET SDK 8.0.
- PostgreSQL instalado e em execução.
- Git.
- Ferramenta dotnet-ef compatível com EF Core 8.

O Visual Studio Code é recomendado, mas não é obrigatório.

Para verificar a instalação do .NET:

```bash
dotnet --version
```

Para instalar a ferramenta Entity Framework CLI,
caso ainda não esteja instalada:

```bash
dotnet tool install --global dotnet-ef --version "8.*"
```

Para verificar sua instalação:

```bash
dotnet ef --version
```

---

## 11. Instalação e execução

### 11.1. Clonar o repositório

```bash
git clone https://github.com/marianamc-maker/Trabalho_de_DSIA-BatStreamer.git
cd Trabalho_de_DSIA-BatStreamer
```

### 11.2. Restaurar as dependências

```bash
dotnet restore
```

### 11.3. Configurar o PostgreSQL

A configuração de exemplo está localizada em:

```text
BatArchive.Web/appsettings.json
```

Exemplo de Connection String:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=batarchive;Username=postgres;Password=postgres"
  }
}
```

Os dados de conexão devem ser ajustados de acordo
com a instalação local do PostgreSQL.

Por segurança, recomenda-se utilizar User Secrets para
armazenar a senha real do banco de dados.

Caso o projeto ainda não possua UserSecretsId:

```bash
dotnet user-secrets init --project BatArchive.Web
```

Configurar a conexão local:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=batarchive;Username=postgres;Password=SUA_SENHA" --project BatArchive.Web
```

Substitua SUA_SENHA pela senha local do PostgreSQL.

No PowerShell, configure o ambiente de desenvolvimento:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

### 11.4. Aplicar as migrations

As migrations já estão versionadas no repositório.

Execute o comando:

```bash
dotnet ef database update --project BatArchive.Infrastructure --startup-project BatArchive.Web
```

Esse comando aplica as migrations e cria a estrutura
do banco de dados, desde que o usuário do PostgreSQL
possua as permissões necessárias.

Não é necessário criar uma nova migration.

### 11.5. Compilar o projeto

```bash
dotnet build
```

### 11.6. Executar a aplicação

```bash
dotnet run --project BatArchive.Web
```

Acesse no navegador:

http://localhost:5015/

Caso outra porta seja utilizada, consulte o endereço
informado no terminal durante a inicialização.

---

## 12. Endereços da aplicação

| Funcionalidade | Endereço |
|---|---|
| Página inicial | http://localhost:5015/ |
| Gerenciamento de sagas | http://localhost:5015/Sagas |
| Gerenciamento de filmes | http://localhost:5015/Filmes |
| API REST | http://localhost:5015/api/filmes |
| Swagger | http://localhost:5015/swagger |

A porta 5015 corresponde ao servidor HTTP da aplicação.

A porta 5432 corresponde ao serviço PostgreSQL.

---

## 13. Dados para demonstração

Após aplicar as migrations, o banco de dados poderá
estar inicialmente vazio.

Para testar o sistema, recomenda-se cadastrar primeiro
uma saga e posteriormente os filmes relacionados.

### Exemplo de saga

- Nome: Trilogia do Cavaleiro das Trevas
- Descrição: Trilogia cinematográfica dirigida por Christopher Nolan.
- Ano de início: 2005
- Ator inicial: Christian Bale

### Exemplos de filmes

| Título | Ano | Duração | Diretor |
|---|---|---|---|
| Batman Begins | 2005 | 140 min | Christopher Nolan |
| The Dark Knight | 2008 | 152 min | Christopher Nolan |
| The Dark Knight Rises | 2012 | 165 min | Christopher Nolan |

Todos os filmes devem ser associados à saga cadastrada.

---

## 14. Estratégia de testes

O projeto possui um roteiro de testes funcionais manuais
para verificar os seguintes comportamentos:

- Operações CRUD de sagas e filmes.
- Relacionamento entre as entidades.
- Persistência dos dados no PostgreSQL.
- Funcionamento das migrations.
- Validação das regras de negócio.
- Funcionamento dos endpoints REST.
- Retorno dos códigos HTTP adequados.
- Integração entre a interface MVC e a API REST.

Os endpoints podem ser testados diretamente pelo Swagger.

---

## 15. Considerações finais

O BatArchive foi desenvolvido com o objetivo de aplicar
os conhecimentos adquiridos na disciplina de Desenvolvimento
em C# e .NET Core.

O projeto reúne conceitos de programação orientada a objetos,
arquitetura em camadas, Repository Pattern, injeção de
dependência, persistência de dados, MVC e desenvolvimento
de APIs REST.

A temática cinematográfica do Batman foi escolhida para
contextualizar esses conceitos em uma aplicação prática,
organizada e funcional.

---

**BatArchive — 2026**

Projeto acadêmico desenvolvido para o curso de Sistemas
de Informação do UNIPAM.
