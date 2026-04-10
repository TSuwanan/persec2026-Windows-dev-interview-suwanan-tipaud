public class Assignment3
{
    public static string Autocomplete(string inputArr)
    {
        string[] arr = inputArr.Replace(",[", " ").Replace("],", " ").Split(' ');
        string search = arr[0];
        string[] options = arr[1].Split(','); ;
        int maxResult = int.Parse(arr[2]);
        string[] newOptions = options.Where(word => word.ToLower().Contains(search)).ToArray();
        string[] sorted = newOptions.OrderBy(x =>
        {
            var lower = x.ToLowerInvariant();
            int i = lower.IndexOf(search);
            if (i == 0) return 0;
            if (i == lower.Length - 2) return 2;
            return 1;
        })
        .ToArray();

        string[] result = sorted.Take(maxResult).ToArray();
        return string.Join(",", result);
    }
}