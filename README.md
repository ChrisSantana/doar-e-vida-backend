# Donating Is Life - Backend API

Sistema de agendamento e histórico de doação de sangue desenvolvido com .NET 9 (C#) seguindo Clean Architecture.

## Arquitetura

O projeto segue os princípios da **Clean Architecture**, dividindo o código em camadas com responsabilidades bem definidas:

```
┌─────────────────────────────────────────┐
│          API Layer (Controllers)         │
├─────────────────────────────────────────┤
│      Identity Layer (Auth, JWT)          │
├─────────────────────────────────────────┤
│     Application Layer (Services, DTOs)   │
├─────────────────────────────────────────┤
│     Data Layer (Repositories, EF Core)   │
├─────────────────────────────────────────┤
│     Domain Layer (Entities, Enums)       │
└─────────────────────────────────────────┘
           ↓
      PostgreSQL Database
```

### Camadas

- **Domain**: Entidades de negócio, enums e value objects
- **Application**: Interfaces, DTOs e lógica de negócio
- **Data**: EF Core DbContext, repositories e migrations
- **Identity**: JWT, validação de providers OAuth, envio de emails
- **API**: Controllers, middleware, configuração de DI

## Tecnologias Utilizadas

- **.NET 9** - Framework principal
- **ASP.NET Core** - Web API
- **Entity Framework Core 9** - ORM
- **PostgreSQL** (Npgsql) - Banco de dados
- **JWT Bearer Authentication** - Autenticação
- **Google.Apis.Auth** - Validação de tokens Google
- **SendGrid** - Envio de emails
- **BCrypt.Net** - Hash de senhas e tokens
- **Swagger/OpenAPI** - Documentação da API
- **xUnit** - Testes unitários
- **Azure** - Cloud hosting (App Service, Key Vault, PostgreSQL)

## Funcionalidades

### Autenticação

- ✅ Login federado via Google/Apple
- ✅ Validação de tokens do provider
- ✅ Geração de JWT interno (access + refresh tokens)
- ✅ Verificação de email com código de 6 dígitos
- ✅ Refresh token rotation
- ✅ Logout com revogação de token
- ✅ Claims-based authorization (roles: Doador, Sistema)

### Gerenciamento de Hemocentros

- ✅ CRUD de hemocentros (BloodCenter)
- ✅ Configuração de vagas recorrentes (ConfigurationVacancy)
- ✅ Vagas alternativas e bloqueios (AlternativeVacancy)
- ✅ Consulta de disponibilidade (próximos 7 dias)

### Doações de Sangue

- ✅ Agendamento de doações
- ✅ Atualização de status (Scheduled, Completed, Canceled, etc.)
- ✅ Histórico de doações do usuário
- ✅ Consulta de doações por hemocentro

### Usuários

- ✅ Perfil do usuário (User)
- ✅ Múltiplas autenticações por usuário (UserAuth)
- ✅ Dados de doador (tipo sanguíneo, Rh, etc.)

## Requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- [Docker](https://www.docker.com/get-started) (opcional)
- [Azure CLI](https://docs.microsoft.com/cli/azure/install-azure-cli) (para deploy)

## Configuração Local

### 1. Clonar o repositório

```bash
git clone <repository-url>
cd new-backend
```

### 2. Configurar o banco de dados

Crie um banco de dados PostgreSQL:

```sql
CREATE DATABASE donating_is_life;
```

### 3. Configurar appsettings.json

Copie o `appsettings.json` e ajuste as configurações:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=donating_is_life;Username=postgres;Password=sua_senha"
  },
  "JwtSettings": {
    "SecretKey": "sua-chave-secreta-muito-longa-aqui-minimo-32-caracteres-para-seguranca",
    "Issuer": "DonatingIsLife",
    "Audience": "DonatingIsLifeApp",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 30
  },
  "GoogleAuth": {
    "ClientId": "seu-google-client-id.apps.googleusercontent.com"
  },
  "AppleAuth": {
    "ClientId": "com.seuapp.bundle",
    "TeamId": "TEAM_ID",
    "KeyId": "KEY_ID"
  },
  "EmailSettings": {
    "SendGridApiKey": "SG.sua-chave-sendgrid",
    "FromEmail": "noreply@donatingislife.com",
    "FromName": "Donating Is Life"
  }
}
```

### 4. Executar migrations

```bash
cd src/DonatingIsLife.Data
dotnet ef database update --startup-project ../DonatingIsLife.Api
```

### 5. Executar a aplicação

```bash
cd src/DonatingIsLife.Api
dotnet run
```

A API estará disponível em:
- HTTP: http://localhost:5000
- HTTPS: https://localhost:5001
- Swagger: https://localhost:5001/swagger

## Estrutura do Projeto

```
DonatingIsLife/
├── src/
│   ├── DonatingIsLife.Domain/
│   │   ├── Entities/           # User, BloodCenter, BloodDonation, etc.
│   │   ├── Enums/              # AuthProvider, UserType, etc.
│   │   └── Common/             # BaseEntity
│   │
│   ├── DonatingIsLife.Application/
│   │   ├── DTOs/               # Request/Response objects
│   │   ├── Interfaces/         # IRepository, IService
│   │   └── Services/           # Business logic
│   │
│   ├── DonatingIsLife.Data/
│   │   ├── ApplicationDbContext.cs
│   │   ├── Repositories/       # Entity-specific repositories
│   │   └── Migrations/         # EF Core migrations
│   │
│   ├── DonatingIsLife.Identity/
│   │   └── Services/           # JWT, OAuth, Email
│   │
│   └── DonatingIsLife.Api/
│       ├── Controllers/        # REST endpoints
│       ├── Program.cs          # DI configuration
│       └── appsettings.json
│
├── tests/
│   ├── DonatingIsLife.UnitTests/
│   └── DonatingIsLife.IntegrationTests/
│
├── Dockerfile
├── azure-pipelines.yml
└── README.md
```

## Endpoints Principais

### Autenticação

```http
POST /api/auth/social-login
POST /api/auth/verify-email-code
POST /api/auth/refresh
POST /api/auth/logout
```

### Hemocentros

```http
GET    /api/bloodcenter
GET    /api/bloodcenter/{id}
POST   /api/bloodcenter
PUT    /api/bloodcenter/{id}
DELETE /api/bloodcenter/{id}
```

### Vagas

```http
GET  /api/availability?bloodCenterId={id}&days=7
```

### Doações

```http
GET    /api/blooddonation
GET    /api/blooddonation/{id}
POST   /api/blooddonation
PUT    /api/blooddonation/{id}
PATCH  /api/blooddonation/{id}/status
```

### Usuário

```http
GET /api/user/profile
```

## Exemplo de Uso

### 1. Login com Google

```bash
POST /api/auth/social-login
Content-Type: application/json

{
  "provider": "google",
  "idToken": "eyJhbGciOiJSUzI1NiIsImtpZCI6..."
}
```

Resposta:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "base64-random-string",
  "expiresIn": 900,
  "user": {
    "userId": "uuid",
    "name": "João Silva",
    "email": "joao@example.com",
    "emailVerified": false
  }
}
```

### 2. Verificar Email

```bash
POST /api/auth/verify-email-code
Content-Type: application/json

{
  "userAuthId": "uuid",
  "code": "123456"
}
```

### 3. Agendar Doação (requer autenticação)

```bash
POST /api/blooddonation
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "slotConfigurationId": "uuid",
  "scheduledDate": "2025-11-15",
  "scheduledTime": "10:00:00",
  "notes": "Primeira doação"
}
```

## Testes

```bash
# Executar todos os testes
dotnet test

# Executar com cobertura
dotnet test /p:CollectCoverage=true /p:CoverageReportFormat=opencover
```

## Docker

### Build da imagem

```bash
docker build -t donating-is-life-api .
```

### Executar container

```bash
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Port=5432;Database=donating_is_life;Username=postgres;Password=postgres" \
  -e JwtSettings__SecretKey="sua-chave-secreta-aqui" \
  donating-is-life-api
```

### Docker Compose

```bash
docker-compose up -d
```

## Deploy para Azure

### Pré-requisitos

1. Conta Azure ativa
2. Azure CLI instalado
3. Azure DevOps configurado

### Setup do Azure

1. **Criar Resource Group**
```bash
az group create --name rg-donating-is-life --location eastus
```

2. **Criar PostgreSQL Database**
```bash
az postgres flexible-server create \
  --name donating-is-life-db \
  --resource-group rg-donating-is-life \
  --location eastus \
  --admin-user dbadmin \
  --admin-password SuaSenhaForte123! \
  --sku-name Standard_B1ms \
  --storage-size 32
```

3. **Criar Key Vault**
```bash
az keyvault create \
  --name kv-donating-is-life \
  --resource-group rg-donating-is-life \
  --location eastus
```

4. **Adicionar secrets ao Key Vault**
```bash
az keyvault secret set --vault-name kv-donating-is-life \
  --name "JwtSecretKey" \
  --value "sua-chave-secreta-aqui"

az keyvault secret set --vault-name kv-donating-is-life \
  --name "ConnectionString" \
  --value "sua-connection-string"
```

5. **Criar App Service**
```bash
az appservice plan create \
  --name plan-donating-is-life \
  --resource-group rg-donating-is-life \
  --sku B1 \
  --is-linux

az webapp create \
  --name donating-is-life-api \
  --resource-group rg-donating-is-life \
  --plan plan-donating-is-life \
  --runtime "DOTNETCORE:9.0"
```

6. **Configurar Managed Identity**
```bash
az webapp identity assign \
  --name donating-is-life-api \
  --resource-group rg-donating-is-life

az keyvault set-policy \
  --name kv-donating-is-life \
  --object-id <managed-identity-id> \
  --secret-permissions get list
```

### CI/CD Pipeline

O arquivo `azure-pipelines.yml` já está configurado para:

1. Build do projeto
2. Executar testes
3. Criar imagem Docker
4. Push para Azure Container Registry
5. Deploy para Azure App Service

## Segurança

- ✅ Tokens JWT assinados com chave secreta (HMAC-SHA256)
- ✅ Refresh tokens hasheados com BCrypt
- ✅ Códigos de verificação hasheados
- ✅ HTTPS obrigatório em produção
- ✅ CORS configurado
- ✅ Secrets no Azure Key Vault
- ✅ Managed Identity para acesso ao Key Vault
- ✅ SQL injection prevention (EF Core parameterized queries)
- ✅ Rate limiting (recomendado adicionar)

## Boas Práticas Implementadas

- Clean Architecture
- Dependency Injection
- Repository Pattern
- DTOs para transfer de dados
- Async/Await para operações I/O
- Global exception handling
- Logging estruturado
- Migrations versionadas
- Testes unitários e de integração

## Monitoramento

Recomendado configurar:

- **Application Insights** para monitoring
- **Log Analytics** para logs centralizados
- **Azure Monitor** para alertas

## Troubleshooting

### Erro: "Unable to connect to database"
- Verifique se o PostgreSQL está rodando
- Verifique a connection string no appsettings.json
- Verifique as credenciais do banco

### Erro: "Pending migrations"
- Execute: `dotnet ef database update --startup-project ../DonatingIsLife.Api`

### Erro: "Invalid JWT token"
- Verifique se a SecretKey é a mesma usada para gerar o token
- Verifique se o token não expirou

## Contribuindo

1. Fork o projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

## Licença

Este projeto está sob a licença MIT.

## Contato

Projeto desenvolvido para o sistema Donating Is Life.

## Links Úteis

- [Documentação .NET 9](https://docs.microsoft.com/dotnet/core/whats-new/dotnet-9)
- [EF Core Migrations](https://docs.microsoft.com/ef/core/managing-schemas/migrations/)
- [Azure App Service](https://docs.microsoft.com/azure/app-service/)
- [Google OAuth](https://developers.google.com/identity/protocols/oauth2)
- [Apple Sign In](https://developer.apple.com/sign-in-with-apple/)
