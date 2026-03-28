namespace LI.BusinessLayer.AcademicBookshop
{
    /// <summary>
    /// Interface for the book purchased reporter.
    /// </summary>
    public interface IBookPurchasedReporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends report to publisher.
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
