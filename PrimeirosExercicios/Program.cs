// PRIMEIROS EXERCÍCIOS
using FirstExercices;
using System.Globalization;

Console.Write("Qual exercício executar?\n" +
    "Digite o número do exercício\n" +
    "Duas pessoas - nomes e idades - pessoa mais velha (1)\n" +
    "Dois funcionários - nomes e salários - salário médio (2)\n" +
    ">");//resposta do usuário

int.TryParse(Console.ReadLine(), out int exercicio);
if (exercicio == 1)
{
    Console.WriteLine("Exercício Pessoas ------------------------------------------------------");

    Person p1, p2;

    p1 = new Person();
    p2 = new Person();

    Console.WriteLine("Dados da primeira pessoa:");
    Console.Write("Nome: "); p1.Nome = Console.ReadLine();
    Console.Write("Idade: "); int.TryParse(Console.ReadLine(), out p1.Idade);

    Console.WriteLine("Dados da segunda pessoa:");
    Console.Write("Nome: "); p2.Nome = Console.ReadLine();
    Console.Write("Idade: "); int.TryParse(Console.ReadLine(), out p2.Idade);

    if (p1.Idade > p2.Idade)
    {
        Console.WriteLine($"Pessoa mais velha: {p1.Nome}");
    }
    else if (p2.Idade > p1.Idade)
    {
        Console.WriteLine($"Pessoa mais velha: {p2.Nome}");
    }
    else
    {
        Console.WriteLine("Ambas as pessoas têm a mesma idade");
    }

}
else if (exercicio == 2)
{

Console.WriteLine("Exercício Funcionários ------------------------------------------------------");

Employee f1, f2;

f1 = new Employee();
f2 = new Employee();

Console.WriteLine("Dados do primeiro funcionário:");
Console.Write("Nome: "); f1.Nome = Console.ReadLine();
Console.Write("Salário: "); decimal.TryParse(Console.ReadLine(), out f1.Salario);

Console.WriteLine("Dados do segundo funcionário:");
Console.Write("Nome: "); f2.Nome = Console.ReadLine();
Console.Write("Salário: "); decimal.TryParse(Console.ReadLine(), out f2.Salario);

decimal salarioMedio = (f1.Salario + f2.Salario) / 2;

Console.WriteLine("Salário médio: " + salarioMedio.ToString("F2", CultureInfo.InvariantCulture));
}
else
{
    Console.WriteLine("Esse exercício não existe");
}
