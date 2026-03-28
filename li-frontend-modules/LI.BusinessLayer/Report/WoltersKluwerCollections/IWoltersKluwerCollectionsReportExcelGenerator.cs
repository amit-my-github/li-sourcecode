using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Interface for the wolters kluwer collections report excel generator.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IWoltersKluwerCollectionsReportExcelGenerator : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Generates the specified wolters kluwer collections report response.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportResponse">The wolters kluwer collections report response.</param>
        /// <returns>
        /// Returns the byte array of the report
        /// </returns>
        byte[] Generate(WoltersKluwerCollectionsReportResponse woltersKluwerCollectionsReportResponse);

        #endregion
    }
}
