namespace Fx
{
    using System;
    using System.IO;
    using System.Threading.Tasks;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public sealed class PackageTests
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        public async Task FX0001()
        {
            //// TODO should you reconsider the assert.that pattern given that there are static extensions now?
            //// TODO does the `processex` pattern actually work? document that there are some intricacies around return value overloads; maybe `processex` works as the "alternate" name for static extensions, but that you really should just have a different pattern for return type overloads?
            //// TODO directory.build.targets
            //// TODO SOURCE_DATE_EPOCH
            //// TODO you changed the versionsuffix in directory.build.props to `local`



            //// TODO once you have this corect for fx.analyzers.globalconfig.tests, add it for each other nuget package

            //// TODO make sure to have a test for everything in playground

            var diagnosticSpecifier = DiagnosticSpecifiers.FX0001;

            var packageSourceDirectory = System.Configuration.ConfigurationManager.AppSettings["PackageSourceDirectory"];
            Assert.IsNotNull(packageSourceDirectory, "PackageSourceDirectory config value is not found");

            await NugetUtility.InstallGlobalConfigPackage(
                typeof(PackageTests).Assembly,
                Path.Combine(TestContext.DeploymentDirectory, diagnosticSpecifier.TestName),
                "_resources.packagetest.csproj",
                diagnosticSpecifier.ResourceName,
                "Fx.Analyzers.GlobalConfig",
                packageSourceDirectory,
                diagnosticSpecifier.DiagnosticResult)
                .ConfigureAwait(false);
        }

        [TestMethod]
        public void StaticExtensionPerf()
        {
            //// TODO you are trying to decide if it makes sense to have an "extension" point similar to `assert.that` even if you have static extensions; you are considering the backwards compatible case where someone doesn't have c#14 and how they would call the static extensions

            var iterationsIterations = 100;
            var iterations = 1000000000;
            System.Diagnostics.Stopwatch stopwatch;
            

            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (int i = 0; i < iterations; ++i)
                {
                    NoExt.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (int i = 0; i < iterations; ++i)
                {
                    Hook.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook2.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (int i = 0; i < iterations; ++i)
                {
                    Hook2.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook3.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (int i = 0; i < iterations; ++i)
                {
                    Hook3.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);
        }
    }

    public static class NoExt
    {
        public static int DoWork(int value)
        {
            return value + 1;
        }
    }

    public readonly ref struct Hook
    {
        public static Hook Ext
        {
            get
            {
                return new Hook();
            }
        }
    }

    public static class HookExtensions
    {
        public static int DoWork(this Hook hook, int value)
        {
            return value + 1;
        }
    }

    public sealed class Hook2
    {
        private Hook2()
        {
        }

        public static Hook2 Ext { get; } = new Hook2();
    }

    public static class Hook2Extensions
    {
        public static int DoWork(this Hook2 hook, int value)
        {
            return value + 1;
        }
    }

    public class Hook3
    {
        private Hook3()
        {
        }

        public static Hook3 Ext { get; } = new Hook3();
    }

    public static class Hook3Extensions
    {
        public static int DoWork(this Hook3 hook, int value)
        {
            return value + 1;
        }
    }
}
