using FundamentosCSharp.Exercicios.Exercicio03;

string placa1 = PlacaUtils.NormalizarPlaca("ABC1D23");
string placa2 = PlacaUtils.NormalizarPlaca("  XYZ9A87  ");
string placa3 = PlacaUtils.NormalizarPlaca("def2g45");
string placa4 = PlacaUtils.NormalizarPlaca("ABC1234");

Console.WriteLine($"Placa normalizada: {placa1} | Válida: {PlacaUtils.PlacaValida(placa1)}");
Console.WriteLine($"Placa normalizada: {placa2} | Válida: {PlacaUtils.PlacaValida(placa2)}");
Console.WriteLine($"Placa normalizada: {placa3} | Válida: {PlacaUtils.PlacaValida(placa3)}");
Console.WriteLine($"Placa normalizada: {placa4} | Válida: {PlacaUtils.PlacaValida(placa4)}");

Console.ReadKey();