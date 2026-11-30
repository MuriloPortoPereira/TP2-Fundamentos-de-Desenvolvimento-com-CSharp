using System;

namespace FundamentosCSharp.Exercicios.Exercicio05;

public class Veiculo
{
    public string Placa;
    public DateTime HorarioEntrada;
    public string Tipo;

    private double _valorPago;

    public double ValorPago
    {
        get
        {
            return _valorPago;
        }
        set
        {
            if (value >= 0)
            {
                _valorPago = value;
            }
        }
    }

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