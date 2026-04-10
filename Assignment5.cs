public class Assignment5
{
    public static int SortStrNumber(string strNumber)
    {
        char[] chrArr = strNumber.ToCharArray();

        Array.Sort(chrArr);     // เรียงจากน้อย → มาก
        Array.Reverse(chrArr);  // กลับเป็น มาก → น้อย

        return Convert.ToInt32(new string(chrArr));
    }
}