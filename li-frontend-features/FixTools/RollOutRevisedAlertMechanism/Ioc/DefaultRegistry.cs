using RollOutRevisedAlertMechanism.Logging;
using RollOutRevisedAlertMechanism.Support;
using StructureMap.Configuration.DSL;

namespace RollOutRevisedAlertMechanism.Ioc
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
            For<ILogger>().Use<Logger>();
            For<IProcessor>().Use<Processor>();
            For<IMigrateAwarenessBoxDocuments>().Use<MigrateAwarenessBoxDocuments>();
            For<IAwarenessBoxDataProvider>().Use<AwarenessBoxDataProvider>();
        }

        #endregion
    }
}
