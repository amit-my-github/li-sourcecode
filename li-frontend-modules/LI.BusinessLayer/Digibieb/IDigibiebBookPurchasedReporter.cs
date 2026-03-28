namespace LI.BusinessLayer.Digibieb
{

    /// <summary>
    /// Interface for the i digibieb book purchased reporter.
    /// </summary>
    public interface IDigibiebBookPurchasedReporter : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends to publisher.
        /// </summary>
        /// <param name="month">The month.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string SendToPublisher(int month, int year);

        #endregion
    }
}
