using PowerAzureRun.Shared.Extensions;
using System.Globalization;
using System.Text;
using System.Windows;

namespace PowerAzureRun.Shared.Util;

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

    public static string? Bold(this string? input)
        => Convert(input, BoldUpperA, BoldLowerA, BoldDigit0);

    public static string? Italic(this string? input)
        => Convert(input, ItalicUpperA, ItalicLowerA, null);

    public static string? BoldItalic(this string? input)
        => Convert(input, BoldItalicUpperA, BoldItalicLowerA, null);

    private static string? Convert(string? input, int upperBase, int lowerBase, int? digitBase)
    {
        if (input is null)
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

    public static string? Underline(this string? text)
    {
        if (text is null)
            return null;

        //const string CombiningLowLine = "\u0332"; // U+0332  ̲
        //const string CombiningDoubleLowLine = "\u0333"; // U+0333  ̳  COMBINING DOUBLE LOW LINE
        const string CombiningDoubleMacron = "\u035F"; // U+035F  ͟  COMBINING DOUBLE MACRON BELOW

        var sb = new StringBuilder(text.Length * 2);
        var enumerator = StringInfo.GetTextElementEnumerator(text);

        while (enumerator.MoveNext())
        {
            string element = enumerator.GetTextElement();
            sb.Append(element);

            if (!string.IsNullOrWhiteSpace(element))
                sb.Append(CombiningDoubleMacron);
        }

        string ret = sb.ToString();
        return ret;
    }


    #region Substring extensions
    public static string SubstringBefore(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.IndexOf(value, comparisonType);
        return index < 0 ? input : input.Substring(0, index);
    }

    public static string SubstringBeforeLast(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.LastIndexOf(value, comparisonType);
        return index < 0 ? input : input.Substring(0, index);
    }

    public static int IndexAfter(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.IndexOf(value, comparisonType);
        return index < 0 ? -1 : index + value.Length;
    }

    public static int IndexAfterLast(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.LastIndexOf(value, comparisonType);
        return index < 0 ? -1 : index + value.Length;
    }

    public static string SubstringAfter(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.IndexAfter(value, comparisonType);
        return index < 0 ? input : input.Substring(index);
    }

    public static string SubstringAfterLast(this string input, string value, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(value);

        int index = input.IndexAfterLast(value, comparisonType);
        return index < 0 ? input : input.Substring(index);
    }

    public static string SubstringBetween(this string input, string startString, string endString, StringComparison comparisonType = StringComparison.Ordinal)
    {
        ArgumentException.ThrowIfNullOrEmpty(input);
        ArgumentException.ThrowIfNullOrEmpty(startString);
        ArgumentException.ThrowIfNullOrEmpty(endString);

        int start = input.IndexAfter(startString, comparisonType);
        if (start < 0)
            start = 0;

        int end = input.IndexOf(endString, start, comparisonType);
        if (end < 0)
            end = input.Length;

        return input[start..end];
    }
    #endregion // Substring extensions



    #region Salvaged from DbStringUtil
    public static string ToLowercaseDashed(string input)
    {
        var sb = new StringBuilder(input.Length * 2);

        sb.Append(char.ToLowerInvariant(input[0]));
        for (int i = 1; i < input.Length; i++)
        {
            char c = input[i];
            if (!char.IsUpper(c))
                sb.Append(c);
            else
            {
                sb.Append('-');
                sb.Append(char.ToLowerInvariant(c));
            }
        }

        return sb.ToString();
    }
    //public static string SetClipboard(object serializeMeCapn, Formatting formatting = Formatting.Indented)
    //{
    //    var settings = new JsonSerializerSettings
    //    {
    //        ContractResolver = new IgnoreRootParentContractResolver(),
    //        Converters = { new PortalStringJsonConverter() }
    //    };
    //    var serialized = JsonConvert.SerializeObject(serializeMeCapn, formatting, settings);
    //    SetClipboard(serialized);
    //    return serialized;
    //}
    public static void SetClipboard(string serialized)
    {
        var staThread = new Thread(() =>
        {
            try
            {
                Clipboard.SetText(serialized);
            }
            catch (Exception ex)
            {
                ex.Show();
                throw;
            }
        });

        staThread.SetApartmentState(ApartmentState.STA);
        staThread.IsBackground = true;
        staThread.Start();
        staThread.Join();
    }
    #endregion // Salvaged from DbStringUtil
}
