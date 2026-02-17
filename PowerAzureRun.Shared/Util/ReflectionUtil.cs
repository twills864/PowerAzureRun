using System.Reflection;

namespace PowerAzureRun.Shared.Util;

public static class ReflectionUtil
{
    public static object? RunStaticMethod<TClass>(string methodName) => RunStaticMethod(typeof(TClass), methodName);
    public static object? RunStaticMethod(Type type, string methodName)
    {
        return type.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, null);
    }

    public static void SetPrivateStaticField<T>(string fieldName, object value)
        => SetPrivateStaticField(typeof(T), fieldName, value);

    public static void SetPrivateStaticField(Type type, string fieldName, object value)
    {
        type.GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, value);
    }
}

