using Juros.Extensions;

namespace Juros;

static class Program
{
    static void Main()
    {
        double valor = 1000;
        DateTime vencimento = new DateTime(2025, 01, 15);
        int tempoAtraso = vencimento.CalcularTempoAtrasoEmDias();
        
        double juros = valor.CalcularJuros(vencimento);
        double valorTotal = valor + juros;
        
        Console.WriteLine("==== JUROS CALCULADO ====");
        Console.WriteLine($"Valor a pagar liquido (sem juros): R$ {valor:F2}");
        Console.WriteLine($"Tempo de atraso (em dias): {tempoAtraso} dias");
        Console.WriteLine($"Juros total: R$ {juros:F2}");
        Console.WriteLine($"Valor total: R$ {valorTotal:F2}");
    }
}