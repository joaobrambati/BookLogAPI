using System.Net;
using System.Text;

namespace Application.Templates;

// Textos do e-mail já traduzidos e com o nome/e-mail do usuário aplicados (ainda sem HTML encode)
public record TextosBoasVindas(
    string Subject,
    string Preheader,
    string Tagline,
    string Greeting,
    string Intro,
    string StepsTitle,
    List<(string Title, string Text)> Steps,
    string Button,
    string FooterReason,
    string FooterIgnore);

// Layout aprovado do e-mail de boas-vindas. Não mudar o layout.
public static class EmailBoasVindasTemplate
{
    private static string H(string valor) => WebUtility.HtmlEncode(valor);

    public static string GerarHtml(TextosBoasVindas t, string idioma, string appUrl, string? logoUrl)
    {
        // Logo é opcional: sem Email:LogoUrl, o topo mostra só o nome BookLog
        var logo = string.IsNullOrWhiteSpace(logoUrl)
            ? string.Empty
            : $"""<img src="{H(logoUrl)}" width="64" height="64" alt="BookLog" style="display:block;border:0;border-radius:14px;">""";
        var margemTitulo = string.IsNullOrWhiteSpace(logoUrl) ? "0" : "12px";

        var passos = new StringBuilder();
        for (var i = 0; i < t.Steps.Count; i++)
        {
            var padding = i == t.Steps.Count - 1 ? "6px" : "18px";
            passos.Append($"""
                      <tr>
                        <td width="40" valign="top" style="padding:0 0 {padding};"><div style="width:28px;height:28px;line-height:28px;border-radius:14px;background:#efe6fa;color:#8033cc;font-size:14px;font-weight:700;text-align:center;">{i + 1}</div></td>
                        <td valign="top" style="padding:2px 0 {padding};">
                          <div style="font-size:16px;font-weight:600;color:#1d1726;">{H(t.Steps[i].Title)}</div>
                          <div style="font-size:14px;line-height:1.55;color:#5c5569;margin-top:2px;">{H(t.Steps[i].Text)}</div>
                        </td>
                      </tr>

            """);
        }

        return $"""
            <!DOCTYPE html>
            <html lang="{H(idioma)}">
            <head><meta charset="UTF-8"><meta name="viewport" content="width=device-width, initial-scale=1.0"><title>{H(t.Subject)}</title></head>
            <body style="margin:0;padding:0;background:#f4f2f8;">
            <div style="display:none;max-height:0;overflow:hidden;opacity:0;">{H(t.Preheader)}</div>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background:#f4f2f8;">
              <tr><td align="center" style="padding:28px 12px;">
                <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="max-width:600px;background:#ffffff;border-radius:16px;overflow:hidden;font-family:-apple-system,BlinkMacSystemFont,'Segoe UI',Roboto,Helvetica,Arial,sans-serif;">
                  <tr><td align="center" style="background:#8033cc;background-image:linear-gradient(135deg,#8033cc 0%,#5b1f9e 100%);padding:36px 24px 32px;">
                    {logo}
                    <div style="margin-top:{margemTitulo};font-size:22px;font-weight:700;color:#ffffff;">BookLog</div>
                    <div style="margin-top:2px;font-size:14px;color:#e6d7f7;">{H(t.Tagline)}</div>
                  </td></tr>
                  <tr><td style="padding:36px 36px 8px;color:#1d1726;">
                    <h1 style="margin:0 0 14px;font-size:24px;line-height:1.25;font-weight:700;color:#1d1726;">{H(t.Greeting)}</h1>
                    <p style="margin:0;font-size:16px;line-height:1.6;color:#4a4357;">{H(t.Intro)}</p>
                  </td></tr>
                  <tr><td style="padding:24px 36px 4px;">
                    <div style="font-size:13px;font-weight:600;color:#8033cc;margin-bottom:12px;">{H(t.StepsTitle)}</div>
                    <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
            {passos}        </table>
                  </td></tr>
                  <tr><td align="center" style="padding:24px 36px 32px;">
                    <a href="{H(appUrl)}" style="display:inline-block;background:#8033cc;color:#ffffff;text-decoration:none;font-size:16px;font-weight:600;padding:14px 32px;border-radius:12px;">{H(t.Button)}</a>
                  </td></tr>
                  <tr><td style="background:#f8f6fb;border-top:1px solid #ece7f3;padding:20px 36px;">
                    <p style="margin:0 0 6px;font-size:12px;line-height:1.5;color:#8a8396;text-align:center;">{H(t.FooterReason)}</p>
                    <p style="margin:0;font-size:12px;line-height:1.5;color:#8a8396;text-align:center;">{H(t.FooterIgnore)}</p>
                  </td></tr>
                </table>
              </td></tr>
            </table>
            </body>
            </html>
            """;
    }

    // Versão em texto puro, para clientes de e-mail que não exibem HTML
    public static string GerarTexto(TextosBoasVindas t, string appUrl)
    {
        var texto = new StringBuilder();
        texto.AppendLine(t.Greeting);
        texto.AppendLine();
        texto.AppendLine(t.Intro);
        texto.AppendLine();
        texto.AppendLine(t.StepsTitle);
        for (var i = 0; i < t.Steps.Count; i++)
            texto.AppendLine($"{i + 1}. {t.Steps[i].Title}: {t.Steps[i].Text}");
        texto.AppendLine();
        texto.AppendLine($"{t.Button}: {appUrl}");
        texto.AppendLine();
        texto.AppendLine("--");
        texto.AppendLine(t.FooterReason);
        texto.AppendLine(t.FooterIgnore);
        return texto.ToString();
    }
}
