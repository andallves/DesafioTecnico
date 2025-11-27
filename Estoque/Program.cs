using System.Text.Json;
using Estoque.Entities;
using Estoque.Entities.Enums;

namespace Estoque;

static class Program
{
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

        var mov = Movimentacao.Movimentar(dados.Estoque, 101, 20, "Entrada de canetas", TipoMovimentacao.Entrada);

        Console.WriteLine("==== MOVIMENTAÇÃO REALIZADA ====");
        Console.WriteLine($"ID: {mov.Id}");
        Console.WriteLine($"Produto: {mov.CodigoProduto}");
        Console.WriteLine($"Tipo: {mov.Tipo}");
        Console.WriteLine($"Quantidade: {mov.Quantidade}");
        Console.WriteLine($"Estoque final: {mov.EstoqueFinal}");
    }
}