using System.Globalization;

namespace GerenciadorEstoque;

class Program
{
    private static readonly CultureInfo CulturaBr = new CultureInfo("pt-BR");

    static void Main(string[] args)
    {
        var estoque = new EstoqueService();
        bool executando = true;

        while (executando)
        {
            Console.WriteLine("\n=== Gerenciador de Estoque ===");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Listar produtos");
            Console.WriteLine("3 - Buscar por nome");
            Console.WriteLine("4 - Atualizar quantidade");
            Console.WriteLine("5 - Remover produto");
            Console.WriteLine("6 - Relatório (estoque baixo e valor total)");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine()?.Trim() ?? string.Empty;

            switch (opcao)
            {
                case "1":
                    Cadastrar(estoque);
                    break;
                case "2":
                    ExibirLista(estoque.ListarTodos(), "Nenhum produto cadastrado.");
                    break;
                case "3":
                    Buscar(estoque);
                    break;
                case "4":
                    Atualizar(estoque);
                    break;
                case "5":
                    Remover(estoque);
                    break;
                case "6":
                    ExibirRelatorio(estoque);
                    break;
                case "0":
                    executando = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void Cadastrar(EstoqueService estoque)
    {
        string nome = LerTextoObrigatorio("Nome do produto: ");
        string categoria = LerTextoObrigatorio("Categoria: ");
        int quantidade = LerInteiro("Quantidade: ", minimo: 0);
        decimal preco = LerDecimal("Preço unitário (ex: 49,90): ");

        var produto = estoque.Adicionar(nome, categoria, quantidade, preco);
        Console.WriteLine($"Produto cadastrado com ID {produto.Id}.");
    }

    static void Buscar(EstoqueService estoque)
    {
        string termo = LerTextoObrigatorio("Digite parte do nome: ");
        var encontrados = estoque.BuscarPorNome(termo);
        ExibirLista(encontrados, "Nenhum produto encontrado com esse nome.");
    }

    static void Atualizar(EstoqueService estoque)
    {
        int id = LerInteiro("ID do produto: ", minimo: 1);
        int novaQtd = LerInteiro("Nova quantidade: ", minimo: 0);

        if (estoque.AtualizarQuantidade(id, novaQtd))
            Console.WriteLine("Quantidade atualizada.");
        else
            Console.WriteLine("Produto não encontrado.");
    }

    static void Remover(EstoqueService estoque)
    {
        int id = LerInteiro("ID do produto para remover: ", minimo: 1);

        if (estoque.Remover(id))
            Console.WriteLine("Produto removido.");
        else
            Console.WriteLine("Produto não encontrado.");
    }

    static void ExibirRelatorio(EstoqueService estoque)
    {
        decimal total = estoque.CalcularValorTotal();
        Console.WriteLine($"\nValor total em estoque: {total.ToString("C", CulturaBr)}");

        var baixos = estoque.ListarEstoqueBaixo(5);
        Console.WriteLine("Produtos com estoque baixo (5 ou menos):");
        ExibirLista(baixos, "Nenhum produto com estoque baixo.");
    }

    static void ExibirLista(List<Produto> produtos, string mensagemVazio)
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine(mensagemVazio);
            return;
        }

        foreach (var produto in produtos)
        {
            Console.WriteLine(produto);
        }
    }

    static string LerTextoObrigatorio(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(entrada)) return entrada;

            Console.WriteLine("Esse campo não pode ficar vazio.");
        }
    }

    static int LerInteiro(string mensagem, int minimo)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine()?.Trim();
            if (int.TryParse(entrada, out int valor) && valor >= minimo) return valor;

            Console.WriteLine($"Digite um número inteiro maior ou igual a {minimo}.");
        }
    }

    static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine()?.Trim();
            if (decimal.TryParse(entrada, NumberStyles.Number, CulturaBr, out decimal valor) && valor > 0)
                return valor;

            Console.WriteLine("Digite um valor válido maior que zero (ex: 49,90).");
        }
    }
}