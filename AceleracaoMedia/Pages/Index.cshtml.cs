using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AceleracaoMedia.Pages;

public class IndexModel : PageModel
{
    [BindProperty] public string? VelocidadeInicial { get; set; }
    [BindProperty] public string? VelocidadeFinal { get; set; }
    [BindProperty] public string? Tempo { get; set; }
    [BindProperty] public string Unidade { get; set; } = "ms";

    public double? Resultado { get; private set; }
    public string? Erro { get; private set; }

    public void OnGet() { }

    public void OnPost()
    {
        if (!TryParse(VelocidadeInicial, out var vi) ||
            !TryParse(VelocidadeFinal, out var vf) ||
            !TryParse(Tempo, out var dt))
        {
            Erro = "Preenche todos os campos com números válidos.";
            return;
        }

        if (dt <= 0)
        {
            Erro = "O intervalo de tempo tem de ser maior que zero.";
            return;
        }

        // Converte km/h para m/s, se necessário
        if (Unidade == "kmh")
        {
            vi /= 3.6;
            vf /= 3.6;
        }

        // a = (vf - vi) / Δt
        Resultado = (vf - vi) / dt;
    }

    private static bool TryParse(string? texto, out double valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;
        return double.TryParse(texto.Trim().Replace(',', '.'),
            NumberStyles.Float, CultureInfo.InvariantCulture, out valor);
    }
}
