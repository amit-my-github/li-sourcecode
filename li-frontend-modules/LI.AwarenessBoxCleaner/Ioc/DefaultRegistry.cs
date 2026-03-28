using LI.AwarenessBoxCleaner.Log;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.AwarenessBoxCleaner.Ioc
{
    /// <summary>
    /// Default registry class
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultRegistry : Registry
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DefaultRegistry"/> class.
        /// </summary>
        public DefaultRegistry()
        {
            RegisterCommonClasses();
            RegisterAwarenessBoxCleaner();
        }

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ILogger>().Use<Logger>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the awareness box cleaner.
        /// </summary>
        private void RegisterAwarenessBoxCleaner()
        {
            For<IAwarenessBoxCleanerProcessor>().Use<AwarenessBoxCleanerProcessor>().AlwaysUnique();
        }

        #endregion
    }
}