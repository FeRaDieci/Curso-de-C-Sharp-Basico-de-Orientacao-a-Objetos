// EXERCÍCIOS DE FIXAÇÃO
using ReinforcementExercises;
using System.Globalization;

Console.WriteLine("Escolha um dos exercícios abaixo para executar:" +
	"\n(Digite o número do exercício)" +
	"\nMedidas de um retângulo - calculo da área, perímetro e diagonal (1)" +
	"\nFuncionário - nome, salário bruto, salário liquido e aumento salarial (2)" +
	"\nNotas de um aluno nos 3 trimestres - aprovado ou reprovado com pontuação faltante (3)" +
	"\nCotação do dólar e conversão de reais para dólares (4)");
int.TryParse(Console.ReadLine(), out int exercicio);

Console.Write("\n\n\n\n\n\n\n\n\n\n");

if (exercicio == 1)
{
	Console.WriteLine("\nExercício: Medidas de um retângulo - calculo da área, perímetro e diagonal\n");

	Rectangle rect = new Rectangle();

	Console.WriteLine("Entre com a largura e a altura do retângulo");

	Console.Write("Largura: ");
	double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out rect.Largura);

	Console.Write("Altura: ");
	double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out rect.Altura);

	Console.WriteLine($"ÁREA: {rect.Area().ToString("f2", CultureInfo.InvariantCulture)}");
	Console.WriteLine($"PERÍMETRO: {rect.Perimetro().ToString("f2", CultureInfo.InvariantCulture)}");
	Console.WriteLine($"DIAGONAL: {rect.Diagonal().ToString("f2", CultureInfo.InvariantCulture)}");
}
else if (exercicio == 2)
{
	Console.WriteLine("\nExercício: Funcionário - nome, salário bruto, salário liquido e aumento salarial\n");

	Employee funcionario = new Employee();

	Console.Write("Nome do funcionário: ");
	funcionario.Nome = Console.ReadLine();

	Console.Write("Salario bruto do funcionário: ");
	decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out funcionario.SalarioBruto);

	Console.Write("Imposto sobre o salário do funcionário: ");
	decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out funcionario.Imposto);

	Console.WriteLine($"\nFuncionário: {funcionario.Nome}, " +
		$"Salário liquido: $ {funcionario.SalarioLiquido().ToString("f2", CultureInfo.InvariantCulture)}\n");

	Console.Write("Digite o percentual de aumento do salário do funcionário: ");
	decimal.TryParse(Console.ReadLine(), out decimal percentualAumento);
	funcionario.AumentoSalarial(percentualAumento);

	Console.WriteLine("\nDados atualizados:" +
		$"\nFuncionário: {funcionario.Nome}, " +
		$"Salário liquido: $ {funcionario.SalarioLiquido().ToString("f2", CultureInfo.InvariantCulture)}\n");
}
else if (exercicio == 3)
{
	Console.WriteLine("\nExercício: Notas de um aluno nos 3 trimestres - aprovado ou reprovado com pontuação faltante\n");

	Student al = new Student();

	Console.Write("Nome do aluno: ");
	al.Nome = Console.ReadLine();

	al.NotaTrim1 = -1;
	al.NotaTrim2 = -1;
	al.NotaTrim3 = -1;

	Console.Write("Digite a nota do aluno no primeiro trimestre (0-30): ");
	bool entradaValida1 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim1);

	Console.Write("Digite a nota do aluno no segundo trimestre (0-35): ");
	bool entradaValida2 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim2);

	Console.Write("Digite a nota do aluno no terceiro trimestre (0-35): ");
	bool entradaValida3 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim3);

	bool notaValida1 = al.NotaTrim1 >= 0 && al.NotaTrim1 <= 30;
	bool notaValida2 = al.NotaTrim2 >= 0 && al.NotaTrim2 <= 35;
	bool notaValida3 = al.NotaTrim3 >= 0 && al.NotaTrim3 <= 35;

	while (!(notaValida1 || notaValida2 || notaValida3) || !(entradaValida1 || entradaValida2 || entradaValida3))
	{
		Console.WriteLine("\nAlguma das notas está com valor inválido. Tente novamente\n");

		Console.Write("Digite novamente a nota do aluno no primeiro trimestre (0-30): ");
		entradaValida1 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim1);

		Console.Write("Digite novamente a nota do aluno no segundo trimestre (0-35): ");
		entradaValida2 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim2);

		Console.Write("Digite novamente a nota do aluno no terceiro trimestre (0-35): ");
		entradaValida3 = double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out al.NotaTrim3);

		notaValida1 = al.NotaTrim1 >= 0 && al.NotaTrim1 <= 30;
		notaValida2 = al.NotaTrim2 >= 0 && al.NotaTrim2 <= 35;
		notaValida3 = al.NotaTrim3 >= 0 && al.NotaTrim3 <= 35;
	}

	al.CalcNotaFinal();
	Console.WriteLine($"NOTA FINAL: {al.NotaFinal.ToString("f2", CultureInfo.InvariantCulture)}");
	al.Avaliacao();
}
else if (exercicio == 4)
{
	Console.WriteLine("\nExercício: Cotação do dólar e conversão de reais para dólares\n");

	Console.Write("Qual é a cotação do dólar? ");
	decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out CurrencyConverter.CotacaoDolar);

	Console.Write("Quantos dólares você vai comprar? ");
	decimal.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out decimal dolaresComprados);

	Console.WriteLine($"Valor a ser pago em reais: R$ {CurrencyConverter.Cambio(dolaresComprados).ToString("f2", CultureInfo.InvariantCulture)}");
}
else
{
	Console.WriteLine("\nEsse exercício não existe");
}