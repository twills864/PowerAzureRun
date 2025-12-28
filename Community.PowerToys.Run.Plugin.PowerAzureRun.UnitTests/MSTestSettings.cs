#if !BUILDING
global using Result = Community.PowerToys.Run.Plugin.PowerAzureRun.DesignTimeResult;
#else
global using Result = Wox.Plugin.Result;
#endif

[assembly: Parallelize(Scope = ExecutionScope.MethodLevel)]
