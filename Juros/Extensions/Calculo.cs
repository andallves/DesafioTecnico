namespace Juros.Extensions;

public static class Calculo
{
    public static double CalcularJuros(this double valor, DateTime vencimento)
    {
        int diasAtraso = vencimento.CalcularTempoAtrasoEmDias();

        double juros = valor * (0.025 * diasAtraso);

        return Math.Round(juros, 2);
    }

    public static int CalcularTempoAtrasoEmDias(this DateTime vencimento)
    {
        var hoje = DateTime.Now.Date;

        if (hoje <= vencimento)
            return 0;

        return (hoje - vencimento).Days;
    }
}