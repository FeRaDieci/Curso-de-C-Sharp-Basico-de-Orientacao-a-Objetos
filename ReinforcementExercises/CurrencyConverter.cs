namespace ReinforcementExercises
{
	internal class CurrencyConverter
	{
		// + __Iof: decimal__
		// + __CotacaoDolar: decimal__
		// --------------------
		// + __Cambio(decimal valorDolarComprado): decimal__

		public static decimal Iof = 6;
		public static decimal CotacaoDolar;

		public static decimal Cambio(decimal valorDolarComprado)
		{
			decimal cobrancaIOF = valorDolarComprado * (Iof / 100);
			return (valorDolarComprado + cobrancaIOF) * CotacaoDolar;
		}
	}
}
