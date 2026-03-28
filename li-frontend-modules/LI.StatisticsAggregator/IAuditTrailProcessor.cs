
namespace LI.StatisticsAggregator
{
    /// <summary>
    /// Interface for audit trail processor class.
    /// </summary>
    public interface IAuditTrailProcessor
    {
        #region Methods

        /// <summary>
        /// Get the administrative audit trail report.
        /// </summary>
        void Process();

        #endregion
    }
}
