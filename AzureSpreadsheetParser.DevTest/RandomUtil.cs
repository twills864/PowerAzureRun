using System.Security.Cryptography;
using System.Text;

namespace AzureSpreadsheetParser.DevTest;

internal static class RandomUtil
{
    public static Guid ToGuid(object o) => ToGuid(o.ToString());
    public static Guid ToGuid(string str)
    {
        var bytes = Encoding.UTF8.GetBytes(str);
        var hash = MD5.HashData(bytes);
        var guid = new Guid(hash);
        return guid;
    }

    // [1, 99]
    public static int ToNumberHash99(string propertyName)
    {
        int hashCode = ToNumberHashIntMax(propertyName);
        return (hashCode % 99) + 1;
    }

    // [0, int.MaxValue]
    public static int ToNumberHashIntMax(string propertyName)
    {
        int hashCode = -1364834216;
        for (int i = 0; i < propertyName.Length; i++)
            hashCode = hashCode * -1521134295 + propertyName[i].GetHashCode();

        return Math.Abs(hashCode);
    }
}
