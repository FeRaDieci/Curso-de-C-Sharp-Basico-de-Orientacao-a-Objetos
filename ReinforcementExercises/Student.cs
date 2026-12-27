using System.Globalization;

namespace ReinforcementExercises
{
	internal class Student
	{
		// Projeto da classe

		// Student
		// -------------
		// Nome: string?
		// NotaTrim1: double
		// NotaTrim2: double
		// NotaTrim3: double
		// NotaFinal: double
		// -------------
		// CalcNotaFinal(): void
		// Avaliacao(): void

		public string? Nome;
		public double NotaTrim1;
		public double NotaTrim2;
		public double NotaTrim3;
		public double NotaFinal;

		public void CalcNotaFinal()
		{
			NotaFinal = NotaTrim1 + NotaTrim2 + NotaTrim3;
		}

		public void Avaliacao()
		{
			if (NotaFinal >= 60)
			{
				Console.WriteLine("APROVADO");
			}
			else
			{
				Console.WriteLine("REPROVADO");
				Console.WriteLine($"FALTOU / FALTARAM {(60 - NotaFinal).ToString("f2", CultureInfo.InvariantCulture)} PONTOS");
			}
		}
	}
}
