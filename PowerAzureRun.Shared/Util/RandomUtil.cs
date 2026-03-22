using System.Security.Cryptography;
using System.Text;

namespace PowerAzureRun.Shared.Util;

public static class RandomUtil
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
    public static int ToHash99(string str)
    {
        int hashCode = ToHashMax(str);
        return 1 + (hashCode % 99);
    }

    // [0, int.MaxValue]
    public static int ToHashMax(string str)
    {
        int hashCode = -1364834216;
        for (int i = 0; i < str.Length; i++)
            hashCode = hashCode * -1521134295 + str[i].GetHashCode();

        return Math.Abs(hashCode);
    }
}
