using LI.StatisticsAggregator.Log;
using StructureMap.Configuration.DSL;
using System.Diagnostics.CodeAnalysis;

namespace LI.StatisticsAggregator.Ioc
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
            RegisterAuditTrailReport();
        }

        /// <summary>
        /// Registers the common classes.
        /// </summary>
        private void RegisterCommonClasses()
        {
            For<ICommandLineArgument>().Use<CommandLineArgument>().AlwaysUnique();
            For<ILogger>().Use<Logger>().AlwaysUnique();
        }

        /// <summary>
        /// Registers the newsletter sender.
        /// </summary>
        private void RegisterAuditTrailReport()
        {
            For<IAuditTrailProcessor>().Use<AuditTrailProcessor>().AlwaysUnique();
        }

        #endregion
    }
}