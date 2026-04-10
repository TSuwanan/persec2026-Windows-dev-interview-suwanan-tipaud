
class Program
{
    static void Main(string[] args)
    {

        int choice = 6; // 👈 เปลี่ยนตรงนี้เพื่อดูผลลัพธ์ข้อสอบ (1 - 6)

        if (choice == 1)
        {
            // Assignment1
            Console.Write("Enter symbol : ");
            string input = Console.ReadLine();

            bool result = Assignment1.IsValid(input);

            Console.WriteLine($"Output: {input} => {result}");

        }
        else if (choice == 2)
        {
            // Assignment2
            Console.Write("Enter Array(string): ");
            string input = Console.ReadLine();
            string result = Assignment2.SortStrings(input);
            Console.WriteLine($"Output: {input} => {result}");
        }
        else if (choice == 3)
        {
            // Assignment3
            Console.Write("Input Autocomplete: ");
            string input = Console.ReadLine();
            string result = Assignment3.Autocomplete(input);
            Console.WriteLine($"Output: {input} => {result}");
        }
        else if (choice == 4)
        {
            // Assignment4
            string input = "";

            bool checkNumberOver = true;
            bool checkIsRoman = true;

            do
            {
                checkNumberOver = true;
                checkIsRoman = true;

                Console.Write("Enter roman numeral string IVXLCDM or number 1-3999 : ");
                input = Console.ReadLine() ?? "";

                input = input.ToUpper(); // ✅ กัน lowercase

                if (int.TryParse(input, out int num))
                {
                    if (num > 3999 || num < 1)
                        checkNumberOver = false;
                }
                else
                {
                    checkIsRoman = Assignment4.IsRoman(input);
                }

            } while (input == "" || !checkNumberOver || !checkIsRoman);

            if (!int.TryParse(input, out int number))
                Console.WriteLine($"Output: {input} => {Assignment4.RomanToInt(input)}");
            else
                Console.WriteLine($"{input} => {Assignment4.IntToRoman(number)}");

        }
        else if (choice == 5)
        {
            // Assignment5
            string input = "";
            int numberInput = 0;
            do
            {
                Console.Write("Enter number > 0 : ");
                input = Console.ReadLine() ?? "0";

                if (!int.TryParse(input, out numberInput))
                {
                    numberInput = 0;
                }

            } while (numberInput <= 0);

            int sortNumber = Assignment5.SortStrNumber(input);

            Console.WriteLine($"{input} => {sortNumber}");

        }
        else if (choice == 6)
        {
            // Assignment6
            string arrInput = "";
            string[] arrStr = Array.Empty<string>();
            bool isNumeric;

            do
            {
                do
                {
                    Console.Write("Enter Array example is [0,5,7] : ");
                    arrInput = Console.ReadLine() ?? "";

                    arrStr = arrInput
                        .Replace("[", "")
                        .Replace("]", "")
                        .Replace(" ", "")
                        .Split(',');

                } while (arrStr.Length > 3);

                isNumeric = true; // ✅ reset ทุกครั้ง
                foreach (string val in arrStr)
                {
                    if (!int.TryParse(val, out _))
                    {
                        isNumeric = false;
                        break;
                    }
                }

            } while (!isNumeric);

            int numInput = 0;
            do
            {
                Console.Write("Enter number > 0 : ");
                int.TryParse(Console.ReadLine(), out numInput);
            }
            while (numInput <= 0);

            Assignment6.SumArrayFibo(arrStr, numInput);
        }
    }
}