using Infrastructure.Email.Implementations;
using Infrastructure.Email.Interfaces;
using Infrastructure.Google.Implementations;
using Infrastructure.Google.Interfaces;
using Infrastructure.Repositories.Implementations;
using Infrastructure.Repositories.Interfaces;
using Infrastructure.Storage.Implementations;
using Infrastructure.Storage.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Resend;

namespace Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
    {
        services.AddScoped<ILivroRepository, LivroRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ISessaoLeituraRepository, SessaoLeituraRepository>();

        services.AddHttpClient<IArmazenamentoService, SupabaseArmazenamentoService>();

        // Resend: a chave vem da configuração (Resend:ApiToken, no user-secrets)
        services.AddResend(_ => { });
        services.AddOptions<ResendClientOptions>()
            .Configure<IConfiguration>((options, configuration) => options.ApiToken = configuration["Resend:ApiToken"] ?? string.Empty);
        services.AddScoped<IEnvioEmailService, ResendEnvioEmailService>();

        services.AddScoped<IGoogleAuthService, GoogleAuthService>();

        return services;
    }
}
