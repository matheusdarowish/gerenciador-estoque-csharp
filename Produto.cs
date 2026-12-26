using System.Globalization;
using System.Text.Json.Serialization;

namespace GerenciadorEstoque;

public class Produto
{
    private static readonly CultureInfo CulturaBr = new CultureInfo("pt-BR");

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }

    [JsonIgnore]
    public decimal ValorTotal => Quantidade * Preco;

    public override string ToString()
    {
        return $"[{Id}] {Nome} | {Categoria} | Qtd: {Quantidade} | Unit.: {Preco.ToString("C", CulturaBr)} | Total: {ValorTotal.ToString("C", CulturaBr)}";
    }
}