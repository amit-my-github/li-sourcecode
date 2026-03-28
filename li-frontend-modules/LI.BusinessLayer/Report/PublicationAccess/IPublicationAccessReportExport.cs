using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.PublicationAccess
{
    /// <summary>
    /// Interface for the publication access report export.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IPublicationAccessReportExport : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Exports the specified publisher identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the export data.
        /// </returns>
        byte[] Export(PublicationAccessExportRequest request);

        #endregion
    }
}