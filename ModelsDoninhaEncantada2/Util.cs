using System.Globalization;
using ItemModels;
using Enums;

public static class Util
{
    public static bool ValidarTipoItem(string entrada, out TipoItem tipoConvertido)
    {
        return Enum.TryParse(entrada, true, out tipoConvertido);
    }
    
    public static bool ValidarRaridadeItem(string entrada, out RaridadeItem raridadeConvertida)
    {
        return Enum.TryParse(entrada, true, out raridadeConvertida);
    }

    public static bool ValidarStatusTipo(string entrada, out StatusTipo statusConvertido)
    {
        return Enum.TryParse(entrada, true, out statusConvertido);
    }
}
