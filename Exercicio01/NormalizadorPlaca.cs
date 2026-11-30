namespace FundamentosCSharp.Exercicios.Exercicio01;

public static class NormalizadorPlaca
{
    public static string Normalizar(string placa)
    {
        string semEspacos = placa.Trim();
        string maiuscula = semEspacos.ToUpper();
        return maiuscula;
    }
}