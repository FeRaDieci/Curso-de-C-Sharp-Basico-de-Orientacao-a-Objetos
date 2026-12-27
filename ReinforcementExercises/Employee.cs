namespace ReinforcementExercises
{
	internal class Employee
	{
		public string? Nome;
		public decimal SalarioBruto;
		public decimal Imposto;

		public decimal SalarioLiquido()
		{
			return SalarioBruto - Imposto;
		}

		public void AumentoSalarial(decimal percentual)
		{
			decimal aumento = SalarioBruto / percentual;
			SalarioBruto += aumento;
		}
	}
}
