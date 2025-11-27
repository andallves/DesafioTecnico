
namespace Juros;

static class Program
{
    static double CalcularJuros(double valor, DateTime vencimento)
    {
        var hoje = DateTime.Now.Date;

        if (hoje <= vencimento)
            return 0;

        int diasAtraso = (hoje - vencimento).Days;

        double juros = valor * (0.025 * diasAtraso);

        return Math.Round(juros, 2);
    }

    static void Main()
    {
        double valor = 1000;
        DateTime vencimento = new DateTime(2025, 01, 15);
        double juros = CalcularJuros(valor, vencimento);
        double valorTotal = valor + juros;
        
        Console.WriteLine("==== JUROS CALCULADO ====");
        Console.WriteLine($"Valor a pagar liquido (sem juros): R$ {valor:F2}");
        Console.WriteLine($"Juros total: R$ {juros:F2}");
        Console.WriteLine($"Valor total: R$ {valorTotal:F2}");
    }
}