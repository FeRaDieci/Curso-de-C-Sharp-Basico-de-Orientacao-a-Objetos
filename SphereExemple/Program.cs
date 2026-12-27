using SphereExemple;
using System.Globalization;

Console.Write("Entre com valor do raio da esfera: ");

double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out double raio);

double circ = Calculator.Circunferencia(raio);
double volume = Calculator.Volume(raio);

Console.WriteLine($"Circunferência: {circ.ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Volume: {volume.ToString("F2", CultureInfo.InvariantCulture)}");
Console.WriteLine($"Valor de PI: {Calculator.Pi.ToString("F2", CultureInfo.InvariantCulture)}");