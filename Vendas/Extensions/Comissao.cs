namespace Vendas.Extensions;

public static class Comissao
{
    public static double CalcularComissao(this double valor)
    {
        return valor switch
        {
            < 100 => 0,
            < 500 => valor * 0.01,
            _ => valor * 0.05
        };
    }
}