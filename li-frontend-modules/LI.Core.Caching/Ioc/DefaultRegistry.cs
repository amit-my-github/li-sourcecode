using LI.Core.Caching.CustomCache;
using LI.Core.Caching.DistributedCache;
using StructureMap.Configuration.DSL;

namespace LI.Core.Caching.Ioc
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
            For<IDistributedCacheClient>().Use<DefaultMemcachedClient>().AlwaysUnique();
            For<ICustomCacheClient>().Use<CustomCacheClient>().AlwaysUnique();
        }

        #endregion
    }
}
