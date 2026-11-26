namespace System.Diagnostics
{
    public static class ProcessExExtensions
    {
        public static void DoWork(this ProcessEx processEx)
        {
        }
    }
}

namespace Fx
{
    using System;
    using System.Diagnostics;
    using System.IO;
    using System.Runtime.CompilerServices;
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
        public void Foo()
        {
            //// TODO undo the stuff from this commit cc89480851eac8564de0367443ea6388d51e6db3

            ProcessEx.Ext.Commence(null);
            ProcessEx.Ext.DoWork();
        }

        [TestMethod]
        public void StaticExtensionPerf()
        {
            //// TODO you are trying to decide if it makes sense to have an "extension" point similar to `assert.that` even if you have static extensions; you are considering the backwards compatible case where someone doesn't have c#14 and how they would call the static extensions

            //// TODO they seem basically indistinguishable; if  you keep increasing the number of iterations, are you really testing the performance? 2 reasons: first, how many people really need to run that many iterations of the exact same thing; second, it just gives the computer more of a chance of having a spike that interferes with a single sku

            var iterationsIterations = 30;
            var iterations = 1000000000;
            System.Diagnostics.Stopwatch stopwatch;


            NoExt.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (long i = 0; i < iterations; ++i)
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
                for (long i = 0; i < iterations; ++i)
                {
                    Hook.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook1.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (long i = 0; i < iterations; ++i)
                {
                    Hook1.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook2.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (long i = 0; i < iterations; ++i)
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
                for (long i = 0; i < iterations; ++i)
                {
                    Hook3.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook4.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (long i = 0; i < iterations; ++i)
                {
                    Hook4.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);


            Hook5.Ext.DoWork(0);
            stopwatch = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < iterationsIterations; ++j)
            {
                for (long i = 0; i < iterations; ++i)
                {
                    Hook5.Ext.DoWork(i);
                }
            }

            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedTicks);
        }
    }

    public static class NoExt
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(long value)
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
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook hook, long value)
        {
            return value + 1;
        }
    }

    public ref struct Hook1
    {
        public static Hook1 Ext
        {
            get
            {
                return new Hook1();
            }
        }
    }

    public static class Hook1Extensions
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook1 hook, long value)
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
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook2 hook, long value)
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
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook3 hook, long value)
        {
            return value + 1;
        }
    }

    public sealed class Hook4
    {
        public static Hook4 Ext { get; } = new Hook4();
    }

    public static class Hook4Extensions
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook4 hook, long value)
        {
            return value + 1;
        }
    }

    public class Hook5
    {
        public static Hook5 Ext { get; } = new Hook5();
    }

    public static class Hook5Extensions
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static long DoWork(this Hook5 hook, long value)
        {
            return value + 1;
        }
    }
}
