using System.Globalization;
using System.Text;

namespace AzureSpreadsheetParser;

public static class StringUtil
{
    // Bold Sans-Serif
    private const int BoldUpperA = 0x1D5D4;
    private const int BoldLowerA = 0x1D5EE;
    private const int BoldDigit0 = 0x1D7EC;

    // Italic Sans-Serif
    private const int ItalicUpperA = 0x1D608;
    private const int ItalicLowerA = 0x1D622;

    // Bold Italic Sans-Serif
    private const int BoldItalicUpperA = 0x1D63C;
    private const int BoldItalicLowerA = 0x1D656;

    public static string Bold(this string input)
        => Convert(input, BoldUpperA, BoldLowerA, BoldDigit0);

    public static string Italic(this string input)
        => Convert(input, ItalicUpperA, ItalicLowerA, null);

    public static string BoldItalic(this string input)
        => Convert(input, BoldItalicUpperA, BoldItalicLowerA, null);

    private static string Convert(string input, int upperBase, int lowerBase, int? digitBase)
    {
        if (input == null)
            return null;

        var sb = new StringBuilder(input.Length);

        foreach (char c in input)
        {
            if (c >= 'A' && c <= 'Z')
                sb.Append(char.ConvertFromUtf32(upperBase + (c - 'A')));

            else if (c >= 'a' && c <= 'z')

                sb.Append(char.ConvertFromUtf32(lowerBase + (c - 'a')));

            else if (digitBase.HasValue && c >= '0' && c <= '9')
                sb.Append(char.ConvertFromUtf32(digitBase.Value + (c - '0')));

            else
                sb.Append(c);
        }

        string converted = sb.ToString();
        return converted;
    }

    public static string Underline(this string text)
    {
        if (text is null)
            return null;

        const string CombiningLowLine = "\u0332"; // U+0332  ̲
        const string CombiningDoubleLowLine = "\u0333"; // U+0333  ̳  COMBINING DOUBLE LOW LINE
        const string CombiningDoubleMacron = "\u035F"; // U+035F  ͟  COMBINING DOUBLE MACRON BELOW

        var sb = new StringBuilder(text.Length * 2);
        var enumerator = StringInfo.GetTextElementEnumerator(text);

        while (enumerator.MoveNext())
        {
            string element = enumerator.GetTextElement();

            if (string.IsNullOrWhiteSpace(element)
                || element.Length > 1)
            {
                sb.Append(element);
                continue;
            }
            //else if (element.Length > 1)
            //{
            //    sb.Append(element);
            //    //sb.Append('\u00A0'); // nbsp
            //    //sb.Append(CombiningDoubleMacron);
            //    continue;
            //}

            sb.Append(element);
            sb.Append(CombiningDoubleMacron);
        }

        string ret = sb.ToString();
        return ret;
    }
}
