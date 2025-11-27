using Estoque.Entities.Enums;

namespace Estoque.Entities;

public class Movimentacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int CodigoProduto { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public TipoMovimentacao Tipo { get; set; }
    public int Quantidade { get; set; }
    public int EstoqueFinal { get; set; }
    
    public static Movimentacao Movimentar(
        List<Produto> estoque,
        int codigoProduto,
        int quantidade,
        string descricao,
        TipoMovimentacao tipo)
    {
        var produto = estoque.FirstOrDefault(x => x.CodigoProduto == codigoProduto);

        if (produto == null)
            throw new Exception("Produto não encontrado.");

        if (tipo == TipoMovimentacao.Saida && produto.Estoque < quantidade)
            throw new Exception("Estoque insuficiente.");

        if (tipo == TipoMovimentacao.Entrada)
            produto.Estoque += quantidade;
        else
            produto.Estoque -= quantidade;

        return new Movimentacao
        {
            CodigoProduto = codigoProduto,
            Quantidade = quantidade,
            Descricao = descricao,
            Tipo = tipo,
            EstoqueFinal = produto.Estoque
        };
    }
}