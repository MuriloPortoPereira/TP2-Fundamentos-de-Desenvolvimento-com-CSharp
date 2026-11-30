using System;
using FundamentosCSharp.Exercicios.Exercicio06;

Veiculo veiculo = new Veiculo("ABC1D23", "Carro");
veiculo.ValorPago = 25.00;

ReciboSaida recibo = new ReciboSaida(veiculo.Placa, veiculo.ValorPago);

Console.WriteLine($"Placa: {recibo.Placa}");
Console.WriteLine($"Valor final pago: {recibo.ValorFinalPago:F2}");

Console.ReadKey();