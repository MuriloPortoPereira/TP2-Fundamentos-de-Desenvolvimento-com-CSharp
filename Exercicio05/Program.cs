using System;
using FundamentosCSharp.Exercicios.Exercicio05;

Veiculo veiculo = new Veiculo("ABC1D23", "Carro");

veiculo.ValorPago = 25.00;
Console.WriteLine($"Valor original: {veiculo.ValorPago:F2}");

veiculo.ValorPago = -10.00;
Console.WriteLine($"Valor após tentar atribuir -10: {veiculo.ValorPago:F2}");

Console.ReadKey();