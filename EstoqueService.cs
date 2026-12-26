using System.Text.Json;

namespace GerenciadorEstoque;

public class EstoqueService
{
    private readonly string _caminhoArquivo;
    private readonly List<Produto> _produtos;

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    public EstoqueService(string caminhoArquivo = "estoque.json")
    {
        _caminhoArquivo = caminhoArquivo;
        _produtos = Carregar();
    }

    public Produto Adicionar(string nome, string categoria, int quantidade, decimal preco)
    {
        int proximoId = _produtos.Count == 0 ? 1 : _produtos.Max(p => p.Id) + 1;

        var produto = new Produto
        {
            Id = proximoId,
            Nome = nome,
            Categoria = categoria,
            Quantidade = quantidade,
            Preco = preco
        };

        _produtos.Add(produto);
        Salvar();
        return produto;
    }

    public List<Produto> ListarTodos()
    {
        return _produtos.OrderBy(p => p.Id).ToList();
    }

    public List<Produto> BuscarPorNome(string termo)
    {
        return _produtos
            .Where(p => p.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase))
            .OrderBy(p => p.Nome)
            .ToList();
    }

    public List<Produto> ListarEstoqueBaixo(int limite = 5)
    {
        return _produtos
            .Where(p => p.Quantidade <= limite)
            .OrderBy(p => p.Quantidade)
            .ToList();
    }

    public bool AtualizarQuantidade(int id, int novaQuantidade)
    {
        var produto = _produtos.FirstOrDefault(p => p.Id == id);
        if (produto is null) return false;

        produto.Quantidade = novaQuantidade;
        Salvar();
        return true;
    }

    public bool Remover(int id)
    {
        var produto = _produtos.FirstOrDefault(p => p.Id == id);
        if (produto is null) return false;

        _produtos.Remove(produto);
        Salvar();
        return true;
    }

    public decimal CalcularValorTotal()
    {
        return _produtos.Sum(p => p.ValorTotal);
    }

    private List<Produto> Carregar()
    {
        if (!File.Exists(_caminhoArquivo))
        {
            return new List<Produto>();
        }

        try
        {
            string json = File.ReadAllText(_caminhoArquivo);
            return JsonSerializer.Deserialize<List<Produto>>(json) ?? new List<Produto>();
        }
        catch (Exception ex) when (ex is JsonException || ex is IOException)
        {
            Console.WriteLine($"Aviso: não foi possível ler {_caminhoArquivo} ({ex.Message}). Iniciando vazio.");
            return new List<Produto>();
        }
    }

    private void Salvar()
    {
        try
        {
            string json = JsonSerializer.Serialize(_produtos, JsonOptions);
            File.WriteAllText(_caminhoArquivo, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Erro ao salvar arquivo de estoque: {ex.Message}");
        }
    }
}