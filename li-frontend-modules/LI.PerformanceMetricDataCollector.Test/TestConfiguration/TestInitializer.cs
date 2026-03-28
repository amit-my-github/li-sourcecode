using LI.Core.Common.Constants;
using LI.PerformanceMetricDataCollector.Ioc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.PerformanceMetricDataCollector.Test.TestConfiguration
{
    /// <summary>
    /// Test initializer class
    /// </summary>
    [TestClass]
    public static class TestInitializer
    {
        /// <summary>
        /// Assemblies the initialize.
        /// </summary>
        /// <param name="context">The context.</param>
        [CLSCompliant(false)]
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            DependencyConfiguration.Configure();
        }

        /// <summary>
        /// Assemblies the cleanup.
        /// </summary>
        [AssemblyCleanup]
#pragma warning disable S1186 // Methods should not be empty
        public static void AssemblyCleanup()
#pragma warning restore S1186 // Methods should not be empty
        {

        }
    }
}
