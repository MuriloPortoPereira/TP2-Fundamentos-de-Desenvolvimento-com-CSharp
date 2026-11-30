using System;

namespace FundamentosCSharp.Exercicios.Exercicio02;

public static class ResumoDiario
{
    public static void MostrarResumo(int totalTickets, double mediaHoras)
    {
        Console.WriteLine($"Tickets processados: {totalTickets} | Permanência média: {mediaHoras:F2} h");
    }
}