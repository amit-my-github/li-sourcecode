using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.Core.Extensions.Test.TestConfiguration
{
    /// <summary>
    /// Test initializer class
    /// </summary>
    [TestClass]
    public class TestInitializer : TestBase
    {
        #region Methods

        /// <summary>
        /// Assemblies the initialize.
        /// </summary>
        /// <param name="context">The context.</param>
        [CLSCompliant(false)]
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture("en-US");
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture("nl-NL");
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

        #endregion
    }
}
