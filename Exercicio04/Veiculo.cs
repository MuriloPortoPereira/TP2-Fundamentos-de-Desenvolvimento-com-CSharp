using System;

namespace FundamentosCSharp.Exercicios.Exercicio04;

public class Veiculo
{
    public string Placa;
    public DateTime HorarioEntrada;
    public string Tipo;

    public Veiculo(string placa, DateTime horarioEntrada, string tipo)
    {
        Placa = placa;
        HorarioEntrada = horarioEntrada;
        Tipo = tipo;
    }

    public Veiculo(string placa, string tipo)
    {
        Placa = placa;
        HorarioEntrada = DateTime.Now;
        Tipo = tipo;
    }
}