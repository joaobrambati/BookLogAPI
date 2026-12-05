using System.Globalization;
using Application.Helpers;
using Application.Resources;
using Application.Services.Interfaces;
using Application.Templates;
using Domain.Entities;
using Infrastructure.Email.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;

namespace Application.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IEnvioEmailService _envioEmail;
    private readonly IStringLocalizer<EmailBoasVindas> _localizer;
    private readonly IConfiguration _configuration;

    public EmailService(IEnvioEmailService envioEmail, IStringLocalizer<EmailBoasVindas> localizer, IConfiguration configuration)
    {
        _envioEmail = envioEmail;
        _localizer = localizer;
        _configuration = configuration;
    }

    public async Task EnviarBoasVindasAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        var appUrl = _configuration["Email:AppUrl"]
            ?? throw new InvalidOperationException("O link do app (Email:AppUrl) não foi configurado.");
        var logoUrl = _configuration["Email:LogoUrl"];

        var idioma = IdiomaHelper.EhSuportado(usuario.IdiomaPreferido) ? usuario.IdiomaPreferido : IdiomaHelper.Padrao;

        // Os textos saem no idioma do usuário (não no da requisição, que aqui nem existe)
        var culturaAnterior = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(idioma);

        TextosBoasVindas textos;
        try
        {
            textos = new TextosBoasVindas(
                Subject: _localizer["subject", usuario.Nome],
                Preheader: _localizer["preheader"],
                Tagline: _localizer["tagline"],
                Greeting: _localizer["greeting", usuario.Nome],
                Intro: _localizer["intro"],
                StepsTitle: _localizer["stepsTitle"],
                Steps:
                [
                    (_localizer["step1Title"], _localizer["step1Text"]),
                    (_localizer["step2Title"], _localizer["step2Text"]),
                    (_localizer["step3Title"], _localizer["step3Text"])
                ],
                Button: _localizer["button"],
                FooterReason: _localizer["footerReason", usuario.Email],
                FooterIgnore: _localizer["footerIgnore"]);
        }
        finally
        {
            CultureInfo.CurrentUICulture = culturaAnterior;
        }

        var html = EmailBoasVindasTemplate.GerarHtml(textos, idioma, appUrl, logoUrl);
        var texto = EmailBoasVindasTemplate.GerarTexto(textos, appUrl);

        // Quebra de linha no nome não pode ir para o assunto
        var assunto = textos.Subject.ReplaceLineEndings(" ");

        await _envioEmail.Enviar(usuario.Email, assunto, html, texto, cancellationToken);
    }
}
