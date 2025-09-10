# Task Manager API

Uma API RESTful para gerenciamento de tarefas desenvolvida em .NET 9.0 com Entity Framework Core e banco de dados InMemory.

## Funcionalidades

- **Criação de Tarefas** - Criar novas tarefas com título, descrição, data de vencimento e usuário
- **Listagem de Tarefas** - Listar todas as tarefas de um usuário específico
- **Busca por ID** - Buscar uma tarefa específica pelo ID
- **Marcar como Concluída** - Marcar tarefas como concluídas
- **Exclusão de Tarefas** - Remover tarefas do sistema
- **Validação de Dados** - Validação robusta de campos obrigatórios e tamanhos
- **Testes Completos** - 27 testes de integração com 100% de cobertura

## Arquitetura

O projeto segue uma arquitetura em camadas (Layered Architecture) com separação de responsabilidades:

```
TaskManager/
├── TaskManager.Api/              # Camada de Apresentação (Controllers)
├── TaskManager.Service/          # Camada de Serviços (Business Logic)
├── TaskManager.Repository/       # Camada de Acesso a Dados
├── TaskManager.CrossCutting/     # Camada de Infraestrutura (Models, DTOs, DbContext)
├── TaskManager.IoC/             # Injeção de Dependência (DI Container)
└── TaskManager.IntegrationTests/ # Testes de Integração
```

## Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) ou superior
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)

## Configuração e Instalação

### 1. Clone o Repositório

```bash
git clone <url-do-repositorio>
cd TaskManager
```

### 2. Restaure as Dependências

```bash
dotnet restore
```

### 3. Compile o Projeto

```bash
dotnet build
```

### 4. Execute a API

```bash
dotnet run --project TaskManager.Api
```

A API estará disponível em:
- **HTTP:** `http://localhost:5090`
- **HTTPS:** `https://localhost:7161`
- **Swagger UI:** `http://localhost:5090` (documentação interativa)
- **Swagger JSON:** `http://localhost:5090/swagger/v1/swagger.json`

## Documentação Swagger

O projeto inclui documentação automática da API através do Swagger/OpenAPI:

### Acesso à Documentação
- **Interface Swagger UI:** `http://localhost:5090`
- **Especificação OpenAPI:** `http://localhost:5090/swagger/v1/swagger.json`

### Como Usar o Swagger
1. Execute a API: `dotnet run --project TaskManager.Api`
2. Abra o navegador em `http://localhost:5090`
3. Explore os endpoints disponíveis
4. Teste as operações diretamente na interface
5. Visualize os modelos de dados e validações

## Endpoints da API

### Base URL
```
http://localhost:5090/api/tasks
```

### 1. Criar Tarefa
```http
POST /api/tasks
Content-Type: application/json

{
  "title": "Título da Tarefa",
  "description": "Descrição da tarefa",
  "dueDate": "2024-12-31T23:59:59Z",
  "userId": "user123"
}
```

**Resposta (201 Created):**
```json
{
  "id": 1,
  "title": "Título da Tarefa",
  "description": "Descrição da tarefa",
  "creationDate": "2024-01-15T10:30:00Z",
  "dueDate": "2024-12-31T23:59:59Z",
  "userId": "user123",
  "isCompleted": false
}
```

### 2. Listar Tarefas do Usuário
```http
GET /api/tasks/{userId}
```

**Resposta (200 OK):**
```json
[
  {
    "id": 1,
    "title": "Título da Tarefa",
    "description": "Descrição da tarefa",
    "creationDate": "2024-01-15T10:30:00Z",
    "dueDate": "2024-12-31T23:59:59Z",
    "userId": "user123",
    "isCompleted": false
  }
]
```

### 3. Buscar Tarefa por ID
```http
GET /api/tasks/task/{id}
```

**Resposta (200 OK):**
```json
{
  "id": 1,
  "title": "Título da Tarefa",
  "description": "Descrição da tarefa",
  "creationDate": "2024-01-15T10:30:00Z",
  "dueDate": "2024-12-31T23:59:59Z",
  "userId": "user123",
  "isCompleted": false
}
```

### 4. Marcar Tarefa como Concluída
```http
PUT /api/tasks/{id}/complete
```

**Resposta (200 OK):**
```json
{
  "id": 1,
  "title": "Título da Tarefa",
  "description": "Descrição da tarefa",
  "creationDate": "2024-01-15T10:30:00Z",
  "dueDate": "2024-12-31T23:59:59Z",
  "userId": "user123",
  "isCompleted": true
}
```

### 5. Excluir Tarefa
```http
DELETE /api/tasks/{id}
```

**Resposta (204 No Content)**

## Executando os Testes

### Executar Todos os Testes
```bash
dotnet test
```

### Executar Apenas os Testes de Integração
```bash
dotnet test TaskManager.IntegrationTests
```

### Executar com Relatório Detalhado
```bash
dotnet test --verbosity normal
```

### Cobertura de Testes
```bash
dotnet test --collect:"XPlat Code Coverage"
```
## Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **Entity Framework Core 9.0** - ORM para acesso a dados
- **InMemory Database** - Banco de dados em memória para desenvolvimento
- **ASP.NET Core Web API** - Framework para APIs REST
- **Swagger/OpenAPI** - Documentação automática da API
- **xUnit** - Framework de testes
- **FluentAssertions** - Biblioteca para asserções mais legíveis
- **Newtonsoft.Json** - Serialização JSON

## Validações Implementadas

### Campos Obrigatórios
- **Title** - Título da tarefa (máximo 200 caracteres)
- **UserId** - ID do usuário (máximo 100 caracteres)
- **DueDate** - Data de vencimento

### Campos Opcionais
- **Description** - Descrição da tarefa (máximo 1000 caracteres)

### Validações Automáticas
- Campos obrigatórios não podem ser nulos ou vazios
- Tamanhos máximos respeitados
- Tipos de dados validados
- Datas em formato ISO 8601

## Como Usar

### 1. Iniciar a API
```bash
dotnet run --project TaskManager.Api
```

### 2. Testar com cURL

**Criar uma tarefa:**
```bash
curl -X POST "http://localhost:5000/api/tasks" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Minha Primeira Tarefa",
    "description": "Esta é uma tarefa de exemplo",
    "dueDate": "2024-12-31T23:59:59Z",
    "userId": "user123"
  }'
```

**Listar tarefas do usuário:**
```bash
curl -X GET "http://localhost:5090/api/tasks/user123"
```

**Marcar tarefa como concluída:**
```bash
curl -X PUT "http://localhost:5090/api/tasks/1/complete"
```

**Excluir tarefa:**
```bash
curl -X DELETE "http://localhost:5090/api/tasks/1"
```

## Autor

Jonas Silva.
