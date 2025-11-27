using System.Text.Json;
using Vendas.Entities;
using Vendas.Extensions;

namespace Vendas;

static class Program
{
    static void Main()
    {
        var basePath = AppContext.BaseDirectory;
        var jsonPath = Path.Combine(basePath, "vendas.json");
        
        if (!File.Exists(jsonPath))
        {
            Console.WriteLine("Arquivo vendas.json não encontrado no diretório:");
            Console.WriteLine(jsonPath);
            return;
        }
        
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var json = File.ReadAllText(jsonPath);
        var dados = JsonSerializer.Deserialize<Root>(json, options);

        var resultado = dados?.Vendas
            .GroupBy(v => v.Vendedor)
            .Select(g => new
            {
                Vendedor = g.Key,
                TotalVendas = g.Sum(x => x.Valor),
                TotalComissao = g.Sum(x => x.Valor.CalcularComissao())
            });

        Console.WriteLine("==== RESULTADO DAS COMISSÕES ====\n");

        if (resultado != null)
            foreach (var item in resultado)
            {
                Console.WriteLine($"Vendedor: {item.Vendedor}");
                Console.WriteLine($"Total de vendas: R$ {item.TotalVendas:F2}");
                Console.WriteLine($"Comissão total: R$ {item.TotalComissao:F2}");
                Console.WriteLine("----------------------------------");
            }
    }
}