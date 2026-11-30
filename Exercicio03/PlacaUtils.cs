namespace FundamentosCSharp.Exercicios.Exercicio03;

public static class PlacaUtils
{
    public static string NormalizarPlaca(string placa)
    {
        string semEspacos = placa.Trim();
        string maiuscula = semEspacos.ToUpper();
        return maiuscula;
    }

    public static bool PlacaValida(string placa)
    {
        if (placa.Length != 7)
        {
            return false;
        }

        return char.IsLetter(placa[0]) &&
               char.IsLetter(placa[1]) &&
               char.IsLetter(placa[2]) &&
               char.IsDigit(placa[3]) &&
               char.IsLetter(placa[4]) &&
               char.IsDigit(placa[5]) &&
               char.IsDigit(placa[6]);
    }
}