class Assignment6
{
    public static void SumArrayFibo(string[] arrNum, int numInput)
    {
        List<int> result = arrNum.Select(int.Parse).ToList();

        // เติมค่าเพิ่ม
        while (result.Count < numInput)
        {
            int sum = result.Sum(); // เอาผลรวมทั้งหมด
            result.Add(sum);
        }

        Console.WriteLine($"f([{string.Join(", ", arrNum)}], {numInput}) => [{string.Join(", ", result)}]");
    }
}