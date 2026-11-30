using System;
using FundamentosCSharp.Exercicios.Exercicio04;

Veiculo veiculo1 = new Veiculo(
    "ABC1D23",
    new DateTime(2026, 11, 23, 8, 30, 0),
    "Carro"
);

Veiculo veiculo2 = new Veiculo("XYZ9A87", "Moto");

Veiculo veiculo3 = new Veiculo(
    "DEF2G45",
    new DateTime(2026, 11, 23, 9, 15, 0),
    "Carro"
);

Console.WriteLine($"Placa: {veiculo1.Placa} | Entrada: {veiculo1.HorarioEntrada} | Tipo: {veiculo1.Tipo}");
Console.WriteLine($"Placa: {veiculo2.Placa} | Entrada: {veiculo2.HorarioEntrada} | Tipo: {veiculo2.Tipo}");
Console.WriteLine($"Placa: {veiculo3.Placa} | Entrada: {veiculo3.HorarioEntrada} | Tipo: {veiculo3.Tipo}");

Console.WriteLine("\nPressione uma tecla para sair...");
Console.ReadKey();