using FundamentosCSharp.Exercicios.Exercicio01;

string placa1 = "ABC1D23";
string placa2 = "  XYZ9A87  ";
string placa3 = "def2g45";

Console.WriteLine("=== Placas não tratadas  ===");
Console.WriteLine($"Placa 1: {placa1}");
Console.WriteLine($"Placa 2: {placa2}");
Console.WriteLine($"Placa 3: {placa3}");


string resultado1 = NormalizadorPlaca.Normalizar(placa1);
string resultado2 = NormalizadorPlaca.Normalizar(placa2);
string resultado3 = NormalizadorPlaca.Normalizar(placa3);

Console.WriteLine("\n=== Placas normalizadas ===");
Console.WriteLine($"Placa normalizada: {resultado1}");
Console.WriteLine($"Placa normalizada: {resultado2}");
Console.WriteLine($"Placa normalizada: {resultado3}");

Console.ReadKey();
