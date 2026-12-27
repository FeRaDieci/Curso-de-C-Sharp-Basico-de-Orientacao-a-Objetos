using System.Globalization;

namespace ProductExemple
{
	internal class Product
	{
		public string? Nome;
		public decimal Preco;
		public int Qtd;

		public decimal ValorTotalEmEstoque()
		{
			return Preco * Qtd;
		}

		public void AdicionarProdutos(int quantidade)
		{
			Qtd += quantidade;
		}

		public void RemoverProdutos(int quantidade)
		{
			Qtd -= quantidade;
		}

		public override string ToString()
		{
			return Nome 
				+ ", $ " 
				+ Preco.ToString("F2", CultureInfo.InvariantCulture) 
				+ ", " + Qtd 
				+ " unidade(s), Total: $ " 
				+ ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
		}
	}
}
