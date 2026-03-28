using LI.Core.Common.Constants;
using StructureMap;

namespace LI.PerformanceMetricDataCollector.DataCollector
{
    /// <summary>
    /// Data collector factory
    /// </summary>
    /// <seealso cref="IDataCollectorFactory" />
    public class DataCollectorFactory : IDataCollectorFactory
    {
        #region Methods

        /// <summary>
        /// Gets the data collector.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Return data collector instance
        /// </returns>
        public IDataCollector GetDataCollector(string source)
        {
            IDataCollector dataCollector = null;
            if(string.Equals(source, PerformanceMetricSource.NewRelic, System.StringComparison.OrdinalIgnoreCase))
            {
                dataCollector = ObjectFactory.GetNamedInstance<IDataCollector>("NewRelicDataCollector");
            }
            return dataCollector;
        } 
        #endregion
    }
}
