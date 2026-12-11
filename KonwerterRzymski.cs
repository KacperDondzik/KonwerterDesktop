using System.Text;

namespace KonwerterDesktop;

public static class KonwerterRzymski
{
    private static readonly int[] WartosciRzymskie =
    [
        1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1
    ];

    private static readonly string[] SymboleRzymskie =
    [
        "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"
    ];

    public static string ArabskieNaRzymskie(int liczba)
    {
        if (liczba < 1 || liczba > 3999)
        {
            return string.Empty;
        }

        var wynik = new StringBuilder();
        int pozostalo = liczba;

        for (int i = 0; i < WartosciRzymskie.Length; i++)
        {
            while (pozostalo >= WartosciRzymskie[i])
            {
                wynik.Append(SymboleRzymskie[i]);
                pozostalo -= WartosciRzymskie[i];
            }
        }

        return wynik.ToString();
    }

    private static int WartoscZnaku(char znak) => znak switch
    {
        'I' => 1,
        'V' => 5,
        'X' => 10,
        'L' => 50,
        'C' => 100,
        'D' => 500,
        'M' => 1000,
        _ => -1
    };

    public static int RzymskieNaArabskie(string? zapisRzymski)
    {
        if (string.IsNullOrEmpty(zapisRzymski))
        {
            return -1;
        }

        int suma = 0;

        for (int i = 0; i < zapisRzymski.Length; i++)
        {
            int biezaca = WartoscZnaku(zapisRzymski[i]);
            if (biezaca == -1)
            {
                return -1;
            }

            if (i + 1 < zapisRzymski.Length)
            {
                int nastepna = WartoscZnaku(zapisRzymski[i + 1]);
                if (nastepna == -1)
                {
                    return -1;
                }

                if (biezaca < nastepna)
                {
                    suma -= biezaca;
                    continue;
                }
            }

            suma += biezaca;
        }

        return suma;
    }
}