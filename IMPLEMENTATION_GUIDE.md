# Guia de Implementação Completo - Donating Is Life Backend

## Visão Geral

Este guia fornece instruções detalhadas para completar a implementação do backend. A estrutura base já está criada:

✅ Solution e projetos configurados
✅ Entidades do Domain layer
✅ DbContext e migrations
✅ Pacotes NuGet instalados

## Estrutura do Projeto

```
DonatingIsLife/
├── src/
│   ├── DonatingIsLife.Domain/         # Entidades, Enums, ValueObjects
│   ├── DonatingIsLife.Application/    # Interfaces, DTOs, Services
│   ├── DonatingIsLife.Data/           # DbContext, Repositories, Migrations
│   ├── DonatingIsLife.Identity/       # JWT, Auth Providers, Email
│   └── DonatingIsLife.Api/            # Controllers, DI, Program.cs
└── tests/
    ├── DonatingIsLife.UnitTests/
    └── DonatingIsLife.IntegrationTests/
```

## Fluxo de Implementação Recomendado

### Fase 1: Application Layer - Interfaces

Criar as interfaces que definem os contratos entre camadas:

**src/DonatingIsLife.Application/Interfaces/Repositories/IRepository.cs**
```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
}
```

**src/DonatingIsLife.Application/Interfaces/Repositories/IUserAuthRepository.cs**
```csharp
public interface IUserAuthRepository : IRepository<UserAuth>
{
    Task<UserAuth?> GetByProviderAndUidAsync(AuthProvider provider, string providerUid);
    Task<UserAuth?> GetByIdWithUserAsync(Guid id);
}
```

**src/DonatingIsLife.Application/Interfaces/Services/IAuthService.cs**
```csharp
public interface IAuthService
{
    Task<SocialLoginResponse> SocialLoginAsync(SocialLoginRequest request);
    Task<VerifyEmailResponse> VerifyEmailCodeAsync(VerifyEmailCodeRequest request);
    Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
```

### Fase 2: Identity Layer - Serviços Core

**src/DonatingIsLife.Identity/Services/JwtTokenService.cs**
```csharp
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateAccessToken(UserAuth userAuth, User user)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, userAuth.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, userAuth.Email),
            new Claim("email_verified", userAuth.EmailVerified.ToString().ToLower()),
            new Claim("doador_id", user.Id.ToString()),
            new Claim("provider", userAuth.Provider.ToString().ToLower()),
            new Claim(ClaimTypes.Role, user.UserType.ToString())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!)
        );
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["JwtSettings:Issuer"],
            audience: _configuration["JwtSettings:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"]!)
            ),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
```

**src/DonatingIsLife.Identity/Services/GoogleTokenValidator.cs**
```csharp
using Google.Apis.Auth;

public class GoogleTokenValidator : IProviderTokenValidator
{
    private readonly IConfiguration _configuration;

    public async Task<ProviderUserInfo?> ValidateTokenAsync(string idToken)
    {
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _configuration["GoogleAuth:ClientId"]! }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

            return new ProviderUserInfo
            {
                ProviderUid = payload.Subject,
                Email = payload.Email,
                Name = payload.Name,
                PhotoUrl = payload.Picture,
                EmailVerified = payload.EmailVerified
            };
        }
        catch
        {
            return null;
        }
    }
}
```

**src/DonatingIsLife.Identity/Services/EmailService.cs**
```csharp
using SendGrid;
using SendGrid.Helpers.Mail;

public class EmailService : IEmailService
{
    private readonly ISendGridClient _sendGridClient;
    private readonly IConfiguration _configuration;

    public async Task SendVerificationCodeAsync(string toEmail, string code)
    {
        var from = new EmailAddress(
            _configuration["EmailSettings:FromEmail"],
            _configuration["EmailSettings:FromName"]
        );
        var to = new EmailAddress(toEmail);
        var subject = "Seu código de verificação - Donating Is Life";
        var htmlContent = $@"
            <h2>Código de Verificação</h2>
            <p>Seu código de verificação é:</p>
            <h1>{code}</h1>
            <p>Este código expira em 15 minutos.</p>
        ";

        var msg = MailHelper.CreateSingleEmail(from, to, subject, null, htmlContent);
        await _sendGridClient.SendEmailAsync(msg);
    }
}
```

**src/DonatingIsLife.Identity/Services/HashService.cs**
```csharp
using BCrypt.Net;

public class HashService : IHashService
{
    public string HashPassword(string password)
    {
        return BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Verify(password, hash);
    }
}
```

### Fase 3: Data Layer - Repositories

**src/DonatingIsLife.Data/Repositories/Repository.cs**
```csharp
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
```

**src/DonatingIsLife.Data/Repositories/UserAuthRepository.cs**
```csharp
public class UserAuthRepository : Repository<UserAuth>, IUserAuthRepository
{
    public UserAuthRepository(ApplicationDbContext context) : base(context) { }

    public async Task<UserAuth?> GetByProviderAndUidAsync(AuthProvider provider, string providerUid)
    {
        return await _dbSet
            .Include(ua => ua.User)
            .FirstOrDefaultAsync(ua => ua.Provider == provider && ua.ProviderUid == providerUid);
    }

    public async Task<UserAuth?> GetByIdWithUserAsync(Guid id)
    {
        return await _dbSet
            .Include(ua => ua.User)
            .FirstOrDefaultAsync(ua => ua.Id == id);
    }
}
```

### Fase 4: Application Layer - Services

**src/DonatingIsLife.Application/Services/AuthService.cs**
```csharp
public class AuthService : IAuthService
{
    private readonly IUserAuthRepository _userAuthRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserRefreshTokenRepository _refreshTokenRepository;
    private readonly IEmailVerificationCodeRepository _verificationCodeRepository;
    private readonly IProviderTokenValidator _googleValidator;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;
    private readonly IHashService _hashService;

    public async Task<SocialLoginResponse> SocialLoginAsync(SocialLoginRequest request)
    {
        // 1. Validar token do provider
        var providerInfo = await _googleValidator.ValidateTokenAsync(request.IdToken);
        if (providerInfo == null)
            throw new UnauthorizedAccessException("Invalid provider token");

        // 2. Buscar ou criar UserAuth
        var provider = Enum.Parse<AuthProvider>(request.Provider, true);
        var userAuth = await _userAuthRepository
            .GetByProviderAndUidAsync(provider, providerInfo.ProviderUid);

        if (userAuth == null)
        {
            // Criar novo usuário
            var user = new User
            {
                Name = providerInfo.Name,
                Email = providerInfo.Email,
                UserType = UserType.Donor
            };
            await _userRepository.AddAsync(user);

            userAuth = new UserAuth
            {
                UserId = user.Id,
                Provider = provider,
                ProviderUid = providerInfo.ProviderUid,
                Email = providerInfo.Email,
                Name = providerInfo.Name,
                PhotoUrl = providerInfo.PhotoUrl,
                EmailVerified = false,
                Status = UserAuthStatus.Active
            };
            await _userAuthRepository.AddAsync(userAuth);
        }

        userAuth.LastLogin = DateTime.UtcNow;
        await _userAuthRepository.UpdateAsync(userAuth);

        // 3. Gerar código de verificação
        var code = Random.Shared.Next(100000, 999999).ToString();
        var codeHash = _hashService.HashPassword(code);

        var verificationCode = new EmailVerificationCode
        {
            UserAuthId = userAuth.Id,
            CodeHash = codeHash,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };
        await _verificationCodeRepository.AddAsync(verificationCode);

        // 4. Enviar email
        await _emailService.SendVerificationCodeAsync(userAuth.Email, code);

        // 5. Gerar tokens
        var user = await _userRepository.GetByIdAsync(userAuth.UserId);
        var accessToken = _jwtTokenService.GenerateAccessToken(userAuth, user!);
        var refreshToken = _jwtTokenService.GenerateRefreshToken();
        var refreshTokenHash = _hashService.HashPassword(refreshToken);

        var refreshTokenEntity = new UserRefreshToken
        {
            UserAuthId = userAuth.Id,
            TokenHash = refreshTokenHash,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };
        await _refreshTokenRepository.AddAsync(refreshTokenEntity);

        return new SocialLoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900, // 15 minutes
            User = new UserInfo
            {
                UserId = user.Id,
                Name = user.Name,
                Email = user.Email,
                EmailVerified = userAuth.EmailVerified
            }
        };
    }

    // Implementar outros métodos...
}
```

### Fase 5: API Layer - Controllers

**src/DonatingIsLife.Api/Controllers/AuthController.cs**
```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("social-login")]
    public async Task<ActionResult<SocialLoginResponse>> SocialLogin(
        [FromBody] SocialLoginRequest request)
    {
        try
        {
            var response = await _authService.SocialLoginAsync(request);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Internal server error" });
        }
    }

    [HttpPost("verify-email-code")]
    public async Task<ActionResult<VerifyEmailResponse>> VerifyEmailCode(
        [FromBody] VerifyEmailCodeRequest request)
    {
        try
        {
            var response = await _authService.VerifyEmailCodeAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<RefreshTokenResponse>> RefreshToken(
        [FromBody] RefreshTokenRequest request)
    {
        try
        {
            var response = await _authService.RefreshTokenAsync(request.RefreshToken);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult> Logout([FromBody] LogoutRequest request)
    {
        try
        {
            await _authService.LogoutAsync(request.RefreshToken);
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
```

### Fase 6: Program.cs Completo

**src/DonatingIsLife.Api/Program.cs**
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using DonatingIsLife.Data;
using DonatingIsLife.Application.Interfaces;
using DonatingIsLife.Application.Services;
using DonatingIsLife.Data.Repositories;
using DonatingIsLife.Identity.Services;
using SendGrid.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserAuthRepository, UserAuthRepository>();
builder.Services.AddScoped<IUserRefreshTokenRepository, UserRefreshTokenRepository>();
builder.Services.AddScoped<IEmailVerificationCodeRepository, EmailVerificationCodeRepository>();
builder.Services.AddScoped<IBloodCenterRepository, BloodCenterRepository>();
builder.Services.AddScoped<IBloodDonationRepository, BloodDonationRepository>();

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IBloodCenterService, BloodCenterService>();
builder.Services.AddScoped<IBloodDonationService, BloodDonationService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAvailabilityService, AvailabilityService>();

// Identity Services
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IHashService, HashService>();
builder.Services.AddScoped<IProviderTokenValidator, GoogleTokenValidator>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddSendGrid(options =>
{
    options.ApiKey = builder.Configuration["EmailSettings:SendGridApiKey"];
});

// Authentication
var key = Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireDoador", policy =>
        policy.RequireRole("Donor"));
    options.AddPolicy("RequireSistema", policy =>
        policy.RequireRole("System", "Admin"));
    options.AddPolicy("RequireEmailVerified", policy =>
        policy.RequireClaim("email_verified", "true"));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

## Próximos Passos

1. Criar todos os DTOs necessários
2. Implementar os repositories restantes
3. Implementar os services restantes
4. Criar todos os controllers
5. Adicionar testes unitários
6. Criar Dockerfile
7. Configurar Azure DevOps pipeline
8. Documentar no README

## Comandos Úteis

```bash
# Executar migrations
cd src/DonatingIsLife.Data
dotnet ef database update --startup-project ../DonatingIsLife.Api

# Rodar a API
cd src/DonatingIsLife.Api
dotnet run

# Rodar testes
dotnet test

# Build completo
dotnet build

# Acessar Swagger
http://localhost:5000/swagger
```

## Configuração do appsettings.json

Adicione a chave secreta JWT (para desenvolvimento):

```json
{
  "JwtSettings": {
    "SecretKey": "sua-chave-secreta-muito-longa-aqui-min-32-caracteres",
    "Issuer": "DonatingIsLife",
    "Audience": "DonatingIsLifeApp",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 30
  }
}
```

Para produção, usar Azure Key Vault!

## Observações Importantes

- Todos os exemplos acima são funcionais mas podem precisar de ajustes
- Lembre-se de implementar tratamento de erros apropriado
- Adicionar logging com ILogger em todos os serviços
- Validar DTOs com DataAnnotations ou FluentValidation
- Implementar paginação nos endpoints de listagem
- Adicionar rate limiting para endpoints de autenticação
