// CONTEÚDO DAS AULAS - EXEMPLO DE PRODUTO EM ESTOQUE
using ProductExemple;
using System.Globalization;

Product p = new Product();

Console.WriteLine("Entre com os dados do produto:");
Console.Write("Nome: "); 
p.Nome = Console.ReadLine();

Console.Write("Preço: "); 
decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out p.Preco);

Console.Write("Quantidade no estoque: "); 
int.TryParse(Console.ReadLine(), out p.Qtd);


Console.WriteLine("\nDados do Produto: " + p);

Console.Write("\nDigite o número de produtos a ser adicionado ao estoque: ");
int.TryParse(Console.ReadLine(), out int qtdAlt);
p.AdicionarProdutos(qtdAlt);

Console.WriteLine("\nDados atualizados: " + p);

Console.Write("\nDigite o número de produtos a ser removida ao estoque: ");
int.TryParse(Console.ReadLine(), out qtdAlt);
p.RemoverProdutos(qtdAlt);

Console.WriteLine("\nDados atualizados: " + p);