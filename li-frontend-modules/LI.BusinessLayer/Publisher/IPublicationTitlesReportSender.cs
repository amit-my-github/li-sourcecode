namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Interface for publication titles report sender class
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublicationTitlesReportSender : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Sends report to publisher.
        /// </summary>
        /// <returns>
        /// Returns response status
        /// </returns>
        string Send();

        #endregion
    }
}