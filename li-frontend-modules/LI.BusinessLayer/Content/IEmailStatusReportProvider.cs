using System.Data;

namespace LI.BusinessLayer.Content
{
    /// <summary>
    /// Interface for the email status report provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IEmailStatusReportProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Emails the status report file.
        /// </summary>
        /// <param name="emailReport">The email report.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns byte array of email status report.
        /// </returns>
        byte[] EmailStatusReportFile(DataTable emailReport, string fileName);

        #endregion
    }
}