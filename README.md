# Developer Evaluation Project - DeveloperStore

## Configuracao e Execucao

### Pre-requisitos

- [Docker](https://www.docker.com/) e Docker Compose
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (para rodar testes localmente)
- [Node.js 20+](https://nodejs.org/) (para o frontend)

### Executando o Backend

```bash
cd template/backend
docker compose up -d
```

Isso inicializa:
- **PostgreSQL** na porta `5432`
- **Redis** na porta `6379`
- **WebAPI** na porta `8080`

A API estara disponivel em: `http://localhost:8080`

### Executando o Frontend

```bash
cd template/frontend
npm install
npm start
```

O frontend estara disponivel em: `http://localhost:4200`

### Parando os servicos

```bash
cd template/backend
docker compose down
```

---

## Executando os Testes

### Testes Unitarios

```bash
cd template/backend
dotnet test tests/Ambev.DeveloperEvaluation.Unit/
```

### Testes de Integracao

```bash
cd template/backend
dotnet test tests/Ambev.DeveloperEvaluation.Integration/
```

### Testes Funcionais

```bash
cd template/backend
dotnet test tests/Ambev.DeveloperEvaluation.Functional/
```

### Todos os Testes

```bash
cd template/backend
dotnet test
```

### Cobertura de Testes

```bash
cd template/backend
dotnet test tests/Ambev.DeveloperEvaluation.Unit/ /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## Endpoints da API

### Autenticacao
| Metodo | Endpoint | Descricao |
|--------|----------|-----------|
| POST | `/api/Auth` | Login (retorna JWT token) |

### Usuarios
| Metodo | Endpoint | Descricao |
|--------|----------|-----------|
| POST | `/api/Users` | Criar usuario (publico) |
| GET | `/api/Users` | Listar usuarios (Admin) |
| GET | `/api/Users/{id}` | Buscar usuario por ID (Admin) |

### Vendas (Sales) - CRUD Completo
| Metodo | Endpoint | Descricao |
|--------|----------|-----------|
| POST | `/api/Sales` | Criar venda |
| GET | `/api/Sales` | Listar vendas |
| GET | `/api/Sales/{id}` | Buscar venda por ID |
| PUT | `/api/Sales/{id}` | Atualizar venda |
| DELETE | `/api/Sales/{id}` | Cancelar venda |
| PATCH | `/api/Sales/{saleId}/items/{itemId}/cancel` | Cancelar item da venda |

### Produtos
| Metodo | Endpoint | Descricao |
|--------|----------|-----------|
| POST | `/api/Products` | Criar produto |
| GET | `/api/Products` | Listar produtos |
| GET | `/api/Products/{id}` | Buscar produto por ID |
| PUT | `/api/Products` | Atualizar produto |

### Carrinhos (Carts)
| Metodo | Endpoint | Descricao |
|--------|----------|-----------|
| POST | `/api/Cart` | Criar carrinho |
| GET | `/api/Cart` | Listar carrinhos |
| GET | `/api/Cart/{id}` | Buscar carrinho por ID |
| PUT | `/api/Cart/{id}` | Atualizar carrinho |
| DELETE | `/api/Cart/{id}` | Excluir carrinho |

---

## Regras de Negocio

### Descontos por Quantidade (por item identico)

| Quantidade | Desconto |
|-----------|----------|
| 1-3 itens | Sem desconto |
| 4-9 itens | 10% |
| 10-20 itens | 20% |
| > 20 itens | **Nao permitido** |

As regras sao aplicadas automaticamente no dominio (`SaleItem.CalculateDiscount()`).

---

## Eventos de Dominio

Os seguintes eventos sao publicados via log estruturado (Serilog):

- **SaleCreated** — ao criar uma venda
- **SaleModified** — ao atualizar uma venda
- **SaleCancelled** — ao cancelar uma venda
- **ItemCancelled** — ao cancelar um item especifico

Os eventos sao registrados no log da aplicacao com `LogInformation`.

---

## Arquitetura

O projeto segue **DDD (Domain-Driven Design)** com separacao de camadas:

```
src/
├── Ambev.DeveloperEvaluation.Domain/       # Entidades, Repositorios, Eventos, Regras
├── Ambev.DeveloperEvaluation.Application/  # Commands, Handlers, Validators, Mappers
├── Ambev.DeveloperEvaluation.ORM/          # EF Core, Migrations, Repositories
├── Ambev.DeveloperEvaluation.WebApi/       # Controllers, DTOs, Middleware
├── Ambev.DeveloperEvaluation.IoC/          # Injecao de Dependencia
└── Ambev.DeveloperEvaluation.Common/       # Utilitarios compartilhados

tests/
├── Ambev.DeveloperEvaluation.Unit/         # Testes unitarios (XUnit + NSubstitute + Bogus + FluentAssertions)
├── Ambev.DeveloperEvaluation.Integration/  # Testes de integracao (EF InMemory)
└── Ambev.DeveloperEvaluation.Functional/   # Testes funcionais (fluxos completos)
```

### Padroes Utilizados

- **CQRS** com MediatR (Commands/Queries)
- **External Identities** para referencia entre dominios
- **Repository Pattern** com Entity Framework Core
- **FluentValidation** para validacoes
- **AutoMapper** para mapeamento entre camadas
- **Serilog** para logs estruturados

---

## Stack Tecnologica

- **Backend**: .NET 8, ASP.NET Core WebAPI
- **ORM**: Entity Framework Core 8
- **Database**: PostgreSQL
- **Cache**: Redis
- **Testes**: XUnit, FluentAssertions, Bogus, NSubstitute
- **Frontend**: Angular 22, Angular Material
- **Containerizacao**: Docker, Docker Compose

---

## Variaveis de Ambiente

O `docker-compose.yml` ja configura todas as variaveis necessarias:

| Variavel | Valor Padrao |
|----------|-------------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL local |
| `ConnectionStrings__Redis` | Redis local |
| `JwtSettings__SecretKey` | Configurado no appsettings |

---

## Use Case

You are a developer on the DeveloperStore team. Now we need to implement the API prototypes.

As we work with `DDD`, to reference entities from other domains, we use the `External Identities` pattern with denormalization of entity descriptions.

Therefore, you will write an API (complete CRUD) that handles sales records. The API needs to be able to inform:

* Sale number
* Date when the sale was made
* Customer
* Total sale amount
* Branch where the sale was made
* Products
* Quantities
* Unit prices
* Discounts
* Total amount for each item
* Cancelled/Not Cancelled

It's not mandatory, but it would be a differential to build code for publishing events of:
* SaleCreated
* SaleModified
* SaleCancelled
* ItemCancelled

If you write the code, **it's not required** to actually publish to any Message Broker. You can log a message in the application log or however you find most convenient.

### Business Rules

* Purchases above 4 identical items have a 10% discount
* Purchases between 10 and 20 identical items have a 20% discount
* It's not possible to sell above 20 identical items
* Purchases below 4 items cannot have a discount

## Overview
This section provides a high-level overview of the project and the various skills and competencies it aims to assess for developer candidates. 

See [Overview](/.doc/overview.md)

## Tech Stack
This section lists the key technologies used in the project, including the backend, testing, frontend, and database components. 

See [Tech Stack](/.doc/tech-stack.md)

## Frameworks
This section outlines the frameworks and libraries that are leveraged in the project to enhance development productivity and maintainability. 

See [Frameworks](/.doc/frameworks.md)

## Project Structure
This section describes the overall structure and organization of the project files and directories. 

See [Project Structure](/.doc/project-structure.md)
