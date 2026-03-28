namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the internal book purchased reporter.
    /// </summary>
    public interface IInternalBookPurchasedReporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends the report.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string Send(int month, int year);

        #endregion
    }
}
