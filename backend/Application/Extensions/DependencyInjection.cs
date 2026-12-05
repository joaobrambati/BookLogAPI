using Application.BackgroundServices;
using Application.Services.Implementations;
using Application.Services.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationDI(this IServiceCollection services)
    {
        services.AddScoped<ILivroService, LivroService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<ISessaoLeituraService, SessaoLeituraService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

        // E-mail de boas-vindas: o cadastro enfileira, o worker envia em segundo plano
        services.AddScoped<IEmailService, EmailService>();
        services.AddSingleton<IFilaEmail, FilaEmail>();
        services.AddHostedService<EmailBoasVindasWorker>();

        return services;
    }
}
