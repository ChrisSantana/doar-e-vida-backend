# Quick Start Guide - Donating Is Life Backend

## ⚡ Start em 5 minutos

### Opção 1: Docker Compose (Recomendado)

```bash
# 1. Iniciar todos os serviços
docker-compose up -d

# 2. Aguardar inicialização (30 segundos)
sleep 30

# 3. Executar migrations
docker-compose exec api dotnet ef database update --project /src/DonatingIsLife.Data --startup-project /src/DonatingIsLife.Api

# 4. Acessar
# API: http://localhost:5000
# Swagger: http://localhost:5000/swagger
# pgAdmin: http://localhost:5050
```

### Opção 2: Local (Desenvolvimento)

```bash
# 1. Instalar dependências
dotnet restore

# 2. Configurar banco (PostgreSQL deve estar rodando)
cd src/DonatingIsLife.Data
dotnet ef database update --startup-project ../DonatingIsLife.Api

# 3. Rodar API
cd ../DonatingIsLife.Api
dotnet run

# 4. Acessar Swagger
# https://localhost:5001/swagger
```

## 📝 Comandos Úteis

### Build & Test

```bash
# Build completo
dotnet build

# Executar testes
dotnet test

# Build de release
dotnet build -c Release

# Limpar build
dotnet clean
```

### Entity Framework (Migrations)

```bash
# Adicionar nova migration
cd src/DonatingIsLife.Data
dotnet ef migrations add <NomeDaMigration> --startup-project ../DonatingIsLife.Api

# Aplicar migrations
dotnet ef database update --startup-project ../DonatingIsLife.Api

# Remover última migration (se não aplicada)
dotnet ef migrations remove --startup-project ../DonatingIsLife.Api

# Listar migrations
dotnet ef migrations list --startup-project ../DonatingIsLife.Api

# Gerar script SQL
dotnet ef migrations script --startup-project ../DonatingIsLife.Api -o migration.sql

# Voltar para migration específica
dotnet ef database update <NomeDaMigration> --startup-project ../DonatingIsLife.Api
```

### Docker

```bash
# Build da imagem
docker build -t donating-is-life-api .

# Executar container
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Database=donating_is_life;Username=postgres;Password=postgres" \
  -e JwtSettings__SecretKey="your-secret-key-here-minimum-32-characters-long" \
  donating-is-life-api

# Ver logs
docker logs -f donating-is-life-api

# Docker Compose
docker-compose up -d        # Iniciar
docker-compose down         # Parar
docker-compose logs -f      # Ver logs
docker-compose ps           # Ver status
docker-compose restart api  # Reiniciar apenas a API
```

### Git

```bash
# Primeiro commit
git add .
git commit -m "feat: initial backend setup with Clean Architecture"

# Criar branch de feature
git checkout -b feature/auth-implementation

# Merge com main
git checkout main
git merge feature/auth-implementation
```

## 🔑 Variáveis de Ambiente

### Desenvolvimento Local

Crie um arquivo `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=donating_is_life;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "development-secret-key-minimum-32-characters-long-for-security-purposes",
    "Issuer": "DonatingIsLife",
    "Audience": "DonatingIsLifeApp",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 30
  },
  "GoogleAuth": {
    "ClientId": "your-google-client-id.apps.googleusercontent.com"
  },
  "EmailSettings": {
    "SendGridApiKey": "SG.your-sendgrid-api-key-here",
    "FromEmail": "noreply@donatingislife.com",
    "FromName": "Donating Is Life"
  }
}
```

### Produção (Azure)

Usar Azure Key Vault:

```bash
# Adicionar secrets ao Key Vault
az keyvault secret set \
  --vault-name kv-donating-is-life \
  --name ConnectionString \
  --value "Host=yourserver.postgres.database.azure.com;Database=donating_is_life;Username=admin;Password=YourPassword123!"

az keyvault secret set \
  --vault-name kv-donating-is-life \
  --name JwtSecretKey \
  --value "your-production-secret-key-very-long-and-secure"

az keyvault secret set \
  --vault-name kv-donating-is-life \
  --name SendGridApiKey \
  --value "SG.your-production-sendgrid-key"
```

## 🧪 Testar a API

### Health Check

```bash
curl http://localhost:5000/health
```

### Login (Exemplo com token Google mockado)

```bash
curl -X POST http://localhost:5000/api/auth/social-login \
  -H "Content-Type: application/json" \
  -d '{
    "provider": "google",
    "idToken": "your-google-id-token-here"
  }'
```

### Criar Hemocentro (Requer autenticação)

```bash
curl -X POST http://localhost:5000/api/bloodcenter \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_ACCESS_TOKEN" \
  -d '{
    "legalName": "Hemocentro São Paulo",
    "tradeName": "Hemocentro SP",
    "document": "12.345.678/0001-99",
    "phone": "(11) 1234-5678",
    "email": "contato@hemocsp.com.br",
    "address": {
      "street": "Av. Paulista",
      "number": "1000",
      "neighborhood": "Bela Vista",
      "city": "São Paulo",
      "state": "SP",
      "postalCode": "01310-100"
    }
  }'
```

## 🗄️ PostgreSQL - Comandos Úteis

### Conectar via psql

```bash
# Local
psql -h localhost -U postgres -d donating_is_life

# Docker
docker-compose exec postgres psql -U postgres -d donating_is_life
```

### Queries úteis

```sql
-- Ver todas as tabelas
\dt

-- Descrever tabela
\d users

-- Contar registros
SELECT COUNT(*) FROM users;

-- Ver usuários criados hoje
SELECT * FROM users WHERE created_at >= CURRENT_DATE;

-- Limpar todos os dados (cuidado!)
TRUNCATE users, user_auths, user_refresh_tokens, email_verification_codes,
         blood_donations, blood_centers, blood_center_configuration_vacancies,
         blood_center_alternative_vacancies, addresses
CASCADE;
```

## 📊 Monitoring & Logs

### Ver logs da aplicação

```bash
# Docker Compose
docker-compose logs -f api

# Kubernetes (futuro)
kubectl logs -f deployment/donating-is-life-api

# Azure App Service
az webapp log tail --name donating-is-life-api --resource-group rg-donating-is-life
```

### Application Insights (Azure)

```bash
# Instalar CLI
npm install -g @microsoft/applicationinsights-cli

# Query logs
ai query "requests | where timestamp > ago(1h)"
```

## 🚀 Deploy

### Deploy Manual (Azure)

```bash
# Login
az login

# Publicar
cd src/DonatingIsLife.Api
dotnet publish -c Release -o ./publish

# Deploy para App Service
az webapp deployment source config-zip \
  --resource-group rg-donating-is-life \
  --name donating-is-life-api \
  --src ./publish.zip
```

### Deploy via Pipeline

```bash
# Trigger pipeline no Azure DevOps
az pipelines run --name "Donating-Is-Life-CI-CD"
```

## 🐛 Troubleshooting

### Erro: "Unable to connect to database"

```bash
# Verificar se PostgreSQL está rodando
docker-compose ps postgres

# Ver logs do PostgreSQL
docker-compose logs postgres

# Testar conexão
psql -h localhost -U postgres -d donating_is_life
```

### Erro: "Pending migrations"

```bash
# Aplicar migrations
cd src/DonatingIsLife.Data
dotnet ef database update --startup-project ../DonatingIsLife.Api
```

### Erro: "JWT token invalid"

- Verificar se SecretKey tem pelo menos 32 caracteres
- Verificar se o token não expirou (15 minutos)
- Verificar se Issuer e Audience estão corretos

### Erro: "Port 5000 already in use"

```bash
# Verificar o que está usando a porta
lsof -i :5000

# Matar processo
kill -9 <PID>

# Ou usar outra porta
dotnet run --urls "http://localhost:5005"
```

## 📚 Recursos Adicionais

- **README.md** - Documentação completa
- **IMPLEMENTATION_GUIDE.md** - Guia de implementação com exemplos
- **PROJECT_SUMMARY.md** - Status do projeto
- **Swagger** - http://localhost:5000/swagger
- **Documentação .NET** - https://docs.microsoft.com/dotnet/
- **EF Core Docs** - https://docs.microsoft.com/ef/core/

## 🎓 Próximos Passos

1. Implementar os Services (AuthService, BloodCenterService, etc.)
2. Implementar os Controllers
3. Adicionar testes unitários
4. Configurar CI/CD
5. Deploy para Azure

Ver **IMPLEMENTATION_GUIDE.md** para instruções detalhadas!

---

**Dica:** Use o Swagger UI (http://localhost:5000/swagger) para testar todos os endpoints interativamente!
