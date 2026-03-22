using System.Security.Cryptography;
using System.Text;

namespace PowerAzureRun.Shared.Util;

public static class RandomUtil
{
    public static Guid ToGuid(object o) => ToGuid(o?.ToString());
    public static Guid ToGuid(string? str)
    {
        if (str is null)
            return Guid.Empty;

        var bytes = Encoding.UTF8.GetBytes(str);
        var hash = MD5.HashData(bytes);
        var guid = new Guid(hash);
        return guid;
    }

    // [min, maxInclusive]
    public static int ToHashRange(string str, int min, int maxInclusive)
    {
        int hashCode = ToHashMax(str);
        return min + (hashCode % (1+maxInclusive));
    }

    // [0, int.MaxValue]
    public static int ToHashMax(string str)
    {
        int hashCode = -1364834216;
        for (int i = 0; i < str.Length; i++)
            hashCode = hashCode * -1521134295 + str[i].GetHashCode();

        return hashCode & 0x7FFFFFFF; // Make off the signed bit
    }
}
