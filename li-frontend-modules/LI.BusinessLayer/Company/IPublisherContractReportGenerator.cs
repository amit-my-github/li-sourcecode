using System.Collections.Generic;
using LI.Model.BusinessModel.Publisher;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the publisher contract report generator.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublisherContractReportGenerator : IBusinessBase
    {
        /// <summary>
        /// Exports the specified export data.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <returns>
        /// Byte array of alerts.
        /// </returns>
        byte[] Export(ICollection<PublisherContractReportData> exportData);

        /// <summary>
        /// Generates the publisher contract report.
        /// </summary>
        /// <param name="exportData">The export data.</param>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>
        /// Returns array of byte;
        /// </returns>
        byte[] GeneratePublisherContractReport(ICollection<PublisherContractItem> exportData, string fileName);
    }
}