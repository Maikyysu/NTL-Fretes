
namespace NTSoluções.Utilitys;

internal static class NumberToWords
{
    private static readonly string[] Units =
    {
        "", "um", "dois", "três", "quatro", "cinco", "seis",
        "sete", "oito", "nove", "dez", "onze", "doze",
        "treze", "quatorze", "quinze", "dezesseis",
        "dezessete", "dezoito", "dezenove"
    };

    private static readonly string[] Tens =
    {
        "", "", "vinte", "trinta", "quarenta",
        "cinquenta", "sessenta", "setenta",
        "oitenta", "noventa"
    };

    private static readonly string[] Hundreds =
    {
        "", "cento", "duzentos", "trezentos",
        "quatrocentos", "quinhentos",
        "seiscentos", "setecentos",
        "oitocentos", "novecentos"
    };

    public static string Convert(decimal value)
    {
        if (value == 0)
            return "zero reais";

        long inteiro = (long)Math.Floor(value);
        int centavos = (int)Math.Round((value - inteiro) * 100);

        string result = "";

        if (inteiro > 0)
        {
            result = ConvertNumber(inteiro);

            result += inteiro == 1 ? " real" : " reais";
        }

        if (centavos > 0)
        {
            if (!string.IsNullOrEmpty(result))
                result += " e ";

            result += ConvertNumber(centavos);
            result += centavos == 1 ? " centavo" : " centavos";
        }

        return result;
    }

    private static string ConvertNumber(long number)
    {
        if (number == 0)
            return "";

        if (number < 20)
            return Units[number];

        if (number < 100)
        {
            return Tens[number / 10] +
                   (number % 10 > 0 ? " e " + Units[number % 10] : "");
        }

        if (number == 100)
            return "cem";

        if (number < 1000)
        {
            return Hundreds[number / 100] +
                   (number % 100 > 0 ? " e " + ConvertNumber(number % 100) : "");
        }

        if (number < 1_000_000)
        {
            return ConvertNumber(number / 1000) +
                   (number / 1000 == 1 ? " mil" : " mil") +
                   (number % 1000 > 0 ? " " + ConvertNumber(number % 1000) : "");
        }

        if (number < 1_000_000_000)
        {
            return ConvertNumber(number / 1_000_000) +
                   (number / 1_000_000 == 1 ? " milhão" : " milhões") +
                   (number % 1_000_000 > 0 ? " " + ConvertNumber(number % 1_000_000) : "");
        }

        return ConvertNumber(number / 1_000_000_000) +
               (number / 1_000_000_000 == 1 ? " bilhão" : " bilhões") +
               (number % 1_000_000_000 > 0 ? " " + ConvertNumber(number % 1_000_000_000) : "");
    }
}