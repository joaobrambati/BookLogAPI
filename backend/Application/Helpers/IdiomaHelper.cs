namespace Application.Helpers;

// Idiomas que o app suporta (usado na validação dos DTOs e na tradução das mensagens da API)
public static class IdiomaHelper
{
    public const string Padrao = "pt-BR";

    // Para cada um (menos o pt-BR) existe um Resources/Mensagens.<idioma>.resx com as traduções
    public static readonly string[] Suportados =
    [
        "pt-BR", // Português (Brasil)
        "en",    // Inglês
        "es",    // Espanhol
        "fr",    // Francês
        "de",    // Alemão
        "it",    // Italiano
        "ru",    // Russo
        "zh-CN", // Chinês (simplificado)
        "ja",    // Japonês
        "ko",    // Coreano
        "hi",    // Hindi
        "bn",    // Bengali
        "id",    // Indonésio
        "tr",    // Turco
        "vi",    // Vietnamita
        "th",    // Tailandês
        "pl",    // Polonês
        "nl"     // Holandês
    ];

    public static bool EhSuportado(string? idioma)
        => idioma is not null && Suportados.Contains(idioma);
}
