using System.Text;
using System.Text.Json.Serialization;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Application.Extensions;
using Infrastructure.Extensions;
using Application.Mapping;
using Application.Helpers;
using Application.Resources;
using BookLogApi.OpenApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// NumberHandling.Strict: números no JSON só como número (não como texto "3").
// Sem isso, o OpenAPI do .NET 10 descreve ids como "integer | string" e o Swagger UI
// acusa "Required field is not provided" mesmo com o campo preenchido.
builder.Services.AddLocalization();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.Strict)
    // Mensagens de validação dos DTOs (ErrorMessage) também são traduzidas pelos arquivos Mensagens.*.resx
    .AddDataAnnotationsLocalization(options =>
        options.DataAnnotationLocalizerProvider = (_, factory) => factory.Create(typeof(Mensagens)));
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});

builder.Services.AddApplicationDI();
builder.Services.AddInfrastructureDI();

builder.Services.AddAutoMapper(typeof(LivroProfile));

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// JWT: a chave fica no user-secrets (Jwt:Key), nunca no appsettings
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("A chave do JWT (Jwt:Key) não foi configurada. Configure no user-secrets.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Mantém os nomes das claims como estão no token ("sub", "email"...)
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// CORS: libera o front (endereços em Cors:Origens no appsettings)
var origensFront = builder.Configuration.GetSection("Cors:Origens").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Front", policy =>
        policy.WithOrigins(origensFront)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openApi/v1.json", "Book Log");
    });
}

app.UseHttpsRedirection();

// Idioma das mensagens da API: vem do header Accept-Language (o front envia o idioma do usuário).
// Idioma não suportado ou sem header: português.
app.UseRequestLocalization(options => options
    .SetDefaultCulture(IdiomaHelper.Padrao)
    .AddSupportedCultures(IdiomaHelper.Suportados)
    .AddSupportedUICultures(IdiomaHelper.Suportados));

app.UseCors("Front");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
