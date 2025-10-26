# Projeto Donating Is Life - Backend .NET 9

## Status da Implementação

### ✅ Concluído

1. **Estrutura da Solution**
   - ✅ Todos os projetos criados (Domain, Application, Data, Identity, Api, Tests)
   - ✅ Referências entre projetos configuradas
   - ✅ Solution (.sln) configurada

2. **Domain Layer**
   - ✅ Todas as entidades criadas (Address, BloodCenter, User, UserAuth, BloodDonation, etc.)
   - ✅ Todos os enums criados (AuthProvider, UserType, BloodDonationStatus, etc.)
   - ✅ BaseEntity com CreatedAt/UpdatedAt

3. **Data Layer**
   - ✅ ApplicationDbContext com todas as configurações do EF Core
   - ✅ Relacionamentos e constraints configurados
   - ✅ Migration inicial criada
   - ✅ Pacotes Npgsql instalados

4. **Configurações Iniciais**
   - ✅ appsettings.json com todas as seções (ConnectionString, JWT, Azure, Email)
   - ✅ Program.cs básico configurado com DbContext e Swagger

### 🔄 Próximos Passos (Arquivos Necessários)

#### Application Layer

**DTOs de Autenticação:**
- VerifyEmailCodeRequest/Response
- RefreshTokenRequest/Response
- LogoutRequest

**DTOs de Entidades:**
- BloodCenterDto, CreateBloodCenterRequest, UpdateBloodCenterRequest
- BloodCenterConfigurationVacancyDto + CRUD DTOs
- BloodCenterAlternativeVacancyDto + CRUD DTOs
- BloodDonationDto, CreateBloodDonationRequest, UpdateBloodDonationStatusRequest
- UserDto, UserProfileResponse
- AvailabilityRequest, AvailabilityResponse, VacancySlotDto

**Interfaces de Repositório:**
- IRepository<T> (genérico)
- IBloodCenterRepository
- IBloodDonationRepository
- IUserRepository
- IUserAuthRepository
- IUserRefreshTokenRepository
- IEmailVerificationCodeRepository

**Interfaces de Serviços:**
- IAuthService
- IBloodCenterService
- IBloodDonationService
- IUserService
- IAvailabilityService

#### Identity Layer

**Serviços de Autenticação:**
- IJwtTokenService
- JwtTokenService (implementação com RSA signing)
- IProviderTokenValidator
- GoogleTokenValidator
- AppleTokenValidator
- IEmailService
- SendGridEmailService
- IHashService (para hash de tokens e códigos)
- HashService (implementação com BCrypt)

**Modelos:**
- TokenResult (access + refresh)
- ProviderUserInfo
- EmailMessage

#### Data Layer

**Repositories (implementações):**
- Repository<T> (genérico com EF Core)
- BloodCenterRepository
- BloodDonationRepository
- UserRepository
- UserAuthRepository
- UserRefreshTokenRepository
- EmailVerificationCodeRepository

#### API Layer

**Controllers:**
- AuthController (social-login, verify-email-code, refresh, logout)
- BloodCenterController (CRUD)
- BloodCenterConfigurationVacancyController (CRUD)
- BloodCenterAlternativeVacancyController (CRUD)
- BloodDonationController (CRUD + history)
- UserController (profile)
- AvailabilityController (GET /availability com cálculo)

**Configuração:**
- Program.cs completo com:
  - JWT Authentication
  - Authorization Policies (RequireRole, EmailVerified)
  - Dependency Injection de todos os serviços
  - CORS
  - Azure Key Vault (opcional, fallback para appsettings)
  - Swagger com JWT bearer support

**Middleware/Filters:**
- ExceptionHandlingMiddleware (global error handling)

#### Tests

**Unit Tests:**
- AuthService.Tests
- BloodCenterService.Tests
- BloodDonationService.Tests
- AvailabilityService.Tests
- JwtTokenService.Tests
- Repository.Tests (com InMemory database)

**Integration Tests:**
- AuthController.IntegrationTests
- BloodCenter.IntegrationTests
- WebApplicationFactory setup

#### Deployment

**Docker:**
- Dockerfile (multi-stage build)
- .dockerignore

**Azure DevOps:**
- azure-pipelines.yml
  - Build
  - Test
  - Docker build/push to ACR
  - Deploy to Azure App Service

**Azure:**
- Key Vault setup guide
- Managed Identity configuration
- App Service configuration

#### Documentação

**README.md:**
- Descrição do projeto
- Arquitetura (diagrama Clean Architecture)
- Requisitos (Docker, .NET 9, PostgreSQL)
- Como rodar localmente
- Como executar migrations
- Variáveis de ambiente
- Como configurar Azure Key Vault
- Como configurar Google/Apple Auth
- Como testar a API (Swagger)
- Pipeline CI/CD
- Estrutura de pastas
- Tecnologias utilizadas

**SETUP.md:**
- Setup detalhado do Azure
- Setup do PostgreSQL no Azure
- Setup do SendGrid
- Setup das credenciais Google/Apple
- Geração de chaves RSA para JWT

## Implementação Necessária de Lógica de Negócio

### Cálculo de Disponibilidade de Vagas

```csharp
// Pseudo-código do algoritmo
Para cada dia nos próximos 7 dias:
  1. Buscar todas as BloodCenterConfigurationVacancy ativas para o hemocentro
  2. Para cada configuração:
     - Verificar se o dia está no período (StartDate/EndDate)
     - Verificar se o dia da semana está em Weekdays (se RecurrenceType = Weekly)
     - Calcular slots disponíveis base = SlotsPerDay
  3. Buscar BloodCenterAlternativeVacancy para o dia:
     - Se Blocked = true: vagas = 0
     - Se AvailableAmount definido: vagas = AvailableAmount
  4. Contar BloodDonations já agendadas para o dia (Status = Scheduled)
  5. Vagas restantes = vagas calculadas - doações agendadas
  6. Retornar lista de slots disponíveis
```

### Validação de Token Provider

**Google:**
```csharp
// Validar id_token do Google
// 1. Fazer request para https://oauth2.googleapis.com/tokeninfo?id_token={token}
// 2. Verificar aud = ClientId configurado
// 3. Verificar exp não expirado
// 4. Extrair sub, email, name, picture
```

**Apple:**
```csharp
// Validar id_token do Apple
// 1. Fazer request para https://appleid.apple.com/auth/keys
// 2. Buscar a chave pública (JWK) correspondente ao kid do token
// 3. Validar assinatura JWT
// 4. Verificar aud, iss, exp
// 5. Extrair sub, email
```

### Email Verification Code

```csharp
// Gerar código de 6 dígitos
var code = Random.Shared.Next(100000, 999999).ToString();

// Hash código antes de armazenar
var codeHash = BCrypt.HashPassword(code);

// Armazenar em EmailVerificationCode com ExpiresAt = Now + 15 minutos

// Enviar email com o código
await emailService.SendVerificationCodeAsync(userEmail, code);
```

### JWT Token Generation

```csharp
// Claims para o access token:
- sub = UserAuth.Id
- email = UserAuth.Email
- email_verified = UserAuth.EmailVerified
- doador_id = User.Id
- roles = ["Doador"] ou ["Sistema"]
- provider = "google" ou "apple"

// Sign com RSA (Azure Key Vault ou local)
// Expire: 15 minutos

// Refresh token:
- Gerar string aleatória (256 bits)
- Hash com BCrypt
- Armazenar em UserRefreshToken com ExpiresAt = Now + 30 dias
```

## Pacotes NuGet Adicionais Necessários

### Identity
```bash
dotnet add src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj package Microsoft.IdentityModel.Tokens
dotnet add src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj package System.IdentityModel.Tokens.Jwt
dotnet add src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj package Google.Apis.Auth
dotnet add src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj package SendGrid
dotnet add src/DonatingIsLife.Identity/DonatingIsLife.Identity.csproj package BCrypt.Net-Next
```

### API
```bash
dotnet add src/DonatingIsLife.Api/DonatingIsLife.Api.csproj package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src/DonatingIsLife.Api/DonatingIsLife.Api.csproj package Azure.Identity
dotnet add src/DonatingIsLife.Api/DonatingIsLife.Api.csproj package Azure.Security.KeyVault.Secrets
dotnet add src/DonatingIsLife.Api/DonatingIsLife.Api.csproj package Microsoft.Extensions.Configuration.AzureKeyVault
```

### Tests
```bash
dotnet add tests/DonatingIsLife.UnitTests/DonatingIsLife.UnitTests.csproj package Moq
dotnet add tests/DonatingIsLife.UnitTests/DonatingIsLife.UnitTests.csproj package FluentAssertions
dotnet add tests/DonatingIsLife.UnitTests/DonatingIsLife.UnitTests.csproj package Microsoft.EntityFrameworkCore.InMemory

dotnet add tests/DonatingIsLife.IntegrationTests/DonatingIsLife.IntegrationTests.csproj package Microsoft.AspNetCore.Mvc.Testing
```

## Comandos para Executar

### Restaurar dependências
```bash
dotnet restore
```

### Build
```bash
dotnet build
```

### Executar migrations (necessita PostgreSQL rodando)
```bash
cd src/DonatingIsLife.Data
dotnet ef database update --startup-project ../DonatingIsLife.Api
```

### Rodar a API
```bash
cd src/DonatingIsLife.Api
dotnet run
```

### Rodar testes
```bash
dotnet test
```

### Criar imagem Docker
```bash
docker build -t donating-is-life-api .
```

## Próxima Ação Recomendada

Continue a implementação criando os arquivos na seguinte ordem:

1. **Application/Interfaces** - Definir contratos
2. **Identity Layer** - Implementar autenticação e JWT
3. **Data/Repositories** - Implementar acesso a dados
4. **Application/Services** - Implementar lógica de negócio
5. **API/Controllers** - Implementar endpoints
6. **Tests** - Criar testes unitários e de integração
7. **Deployment** - Dockerfile e pipeline
8. **Documentation** - README completo

Este projeto está bem estruturado e segue as melhores práticas de Clean Architecture!
