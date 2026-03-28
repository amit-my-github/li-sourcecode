namespace LI.PerformanceMetricDataCollector.DataCollector
{
    /// <summary>
    /// Data collector factory interface
    /// </summary>
    public interface IDataCollectorFactory
    {
        #region Methods

        /// <summary>
        /// Gets the data collector.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>Return data collector instance</returns>
        IDataCollector GetDataCollector(string source);

        #endregion
    }
}