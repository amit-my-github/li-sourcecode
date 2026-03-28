using LI.Core.Caching.MemoryCache;
using LI.Core.Common.Constants;
using LI.Resources.Localization;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Mapping;
using LI.WebApi.Test.TestConfiguration.Resources;
using LI.WebApi.Test.TestData;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace LI.WebApi.Test.TestConfiguration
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
        [AssemblyInitialize]
        public static void AssemblyInit(TestContext context)
        {
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CreateSpecificCulture(CultureCode.EnglishUnitedStates);
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CreateSpecificCulture(CultureCode.DutchNetherlands);
            AutoMapperConfiguration.Configure();
            Ioc.ContainerBootstrapper.BootstrapStructureMap();
            MemoryCacheClient.Put(CacheKeys.SubSiteInformation, SubSiteInformation.SubSites);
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
