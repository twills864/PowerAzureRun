#if !BUILDING
global using Result = Community.PowerToys.Run.Plugin.PowerAzureRun.DesignTimeResult;
#else
global using Result = Wox.Plugin.Result;
#endif

using PowerAzureRun.AzureConfigParser;
using Community.PowerToys.Run.Plugin.PowerAzureRun;
using PowerAzureRun.Shared.Util;

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]

[TestClass]
public static class PowerAzureRunTests
{
    public static Main Plugin { get; private set; } = null!;

    [AssemblyInitialize]
    public static void AssemblyInit(TestContext context)
    {
        // This runs once before ALL tests in the assembly
        ReflectionUtil.RunStaticMethod(typeof(AzureConfig), "InitForUnitTests");
        Plugin = Main.InitForUnitTests();
    }


    //[AssemblyCleanup]
    //public static void AssemblyCleanup()
    //{
    //    // Runs once after ALL tests complete
    //}
}