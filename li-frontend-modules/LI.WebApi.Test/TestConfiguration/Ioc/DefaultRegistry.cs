using LI.Resources.Localization;
using LI.Resources.Localization.Core;
using StructureMap.Configuration.DSL;

namespace LI.WebApi.Test.TestConfiguration.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            #region Resource manager
            
            For<IResourceManager>().Use<FakeResourceManager>();

            #endregion
        }

        #endregion
    }
}
