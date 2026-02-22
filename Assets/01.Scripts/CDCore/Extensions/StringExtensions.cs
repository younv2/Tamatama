using System;
using System.Text;


public static class StringExtensions
{
    /* Extensions */
    public static bool IsNullOrEmpty(this String str)
    {
        if (str == null || str == "")
            return true;
        return false;
    }

    public static void Reverse(this StringBuilder sb)
    {
        char ch;
        int end = sb.Length - 1;
        int start = 0;

        while (end - start > 0)
        {
            ch = sb[end];
            sb[end] = sb[start];
            sb[start] = ch;
            start++;
            end--;
        }
    }
}

