using System.Text.Json;

public class Produto
{
    public int CodigoProduto { get; set; }
    public string DescricaoProduto { get; set; }
    public int Estoque { get; set; }
}

public class Root
{
    public List<Produto> Estoque { get; set; }
}

public class Movimentacao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int CodigoProduto { get; set; }
    public string Descricao { get; set; }
    public string Tipo { get; set; } // entrada | saída
    public int Quantidade { get; set; }
    public int EstoqueFinal { get; set; }
}

class Program
{
    static Movimentacao Movimentar(
        List<Produto> estoque,
        int codigoProduto,
        int quantidade,
        string descricao,
        string tipo)
    {
        var produto = estoque.FirstOrDefault(x => x.CodigoProduto == codigoProduto);

        if (produto == null)
            throw new Exception("Produto não encontrado.");

        if (tipo == "saida" && produto.Estoque < quantidade)
            throw new Exception("Estoque insuficiente.");

        if (tipo == "entrada")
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

    static void Main()
    {
        var basePath = AppContext.BaseDirectory;
        var jsonPath = Path.Combine(basePath, "estoque.json");
        
        if (!File.Exists(jsonPath))
        {
            Console.WriteLine("Arquivo estoque.json não encontrado no diretório:");
            Console.WriteLine(jsonPath);
            return;
        }
        
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var json = File.ReadAllText(jsonPath);
        var dados = JsonSerializer.Deserialize<Root>(json, options);

        var mov = Movimentar(dados.Estoque, 101, 20, "Entrada de canetas", "entrada");

        Console.WriteLine("==== MOVIMENTAÇÃO REALIZADA ====");
        Console.WriteLine($"ID: {mov.Id}");
        Console.WriteLine($"Produto: {mov.CodigoProduto}");
        Console.WriteLine($"Tipo: {mov.Tipo}");
        Console.WriteLine($"Quantidade: {mov.Quantidade}");
        Console.WriteLine($"Estoque final: {mov.EstoqueFinal}");
    }
}