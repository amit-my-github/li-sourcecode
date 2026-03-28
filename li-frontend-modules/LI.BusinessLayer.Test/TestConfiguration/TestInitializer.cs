using LI.BusinessLayer.Mapping;
using LI.BusinessLayer.Test.TestConfiguration.Resources;
using LI.Core.Common.Constants;
using LI.Resources.Localization;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.BusinessLayer.Test.TestConfiguration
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
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            AutoMapperConfiguration.Configure();
            BusinessLayer.Ioc.ContainerBootstrapper.Initialize();
            Ioc.ContainerBootstrapper.Initialize();
            FakeResourceManager.InitializeResources(ResourceManager.GetResources());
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
