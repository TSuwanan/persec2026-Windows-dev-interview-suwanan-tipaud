public class Assignment2
{
    public static string SortStrings(string inputArr)
    {
        string[] str = inputArr.Split(',');
        string[] newStr = str.OrderBy(x => x.Substring(0, 2))
        .ThenBy(x => int.Parse(x.Substring(2)))
        .ToArray();
        return string.Join(",", newStr);
    }
}