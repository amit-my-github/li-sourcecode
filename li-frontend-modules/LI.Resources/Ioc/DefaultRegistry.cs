using LI.Resources.Localization.Core;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.Resources.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    /// <seealso cref="Registry" />
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            For<IResourceReader>().Use<ResXResourceReader>();
            For<IResourceManager>().Use<ResourceManager>();
        }

        #endregion
    }
}
