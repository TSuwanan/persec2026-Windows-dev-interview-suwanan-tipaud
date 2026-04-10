public class Assignment4
{
    public static int RomanToInt(string strRoman)
    {
        Dictionary<string, int> map = new Dictionary<string, int> {
            {"M",1000},{"CM",900},{"D",500},{"CD",400},
            {"C",100}, {"XC",90}, {"L",50}, {"XL",40},
            {"X",10},  {"IX",9},  {"V",5},  {"IV",4}, {"I",1}
        };

        int result = 0;
        int i = 0;

        while (i < strRoman.Length)
        {
            if (i + 1 < strRoman.Length && map.ContainsKey(strRoman.Substring(i, 2)))
            {
                result += map[strRoman.Substring(i, 2)];
                i += 2;
            }
            else
            {
                result += map[strRoman.Substring(i, 1)];
                i += 1;
            }
        }

        return result;
    }

    public static string IntToRoman(int strInt)
    {
        int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] symbols = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        string result = "";

        for (int i = 0; i < values.Length; i++)
        {
            while (strInt >= values[i])
            {
                result += symbols[i];
                strInt -= values[i];
            }
        }

        return result;
    }

    public static bool IsRoman(string s)
    {
        string romanChars = "IVXLCDM";
        return s.All(c => romanChars.Contains(c));
    }
}