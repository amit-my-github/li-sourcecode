using LI.Model.BusinessModel.Reports.WoltersKluwerCollections;

namespace LI.BusinessLayer.Report.WoltersKluwerCollections
{
    /// <summary>
    /// Interface for the wolters kluwer collections data provider.
    /// </summary>
    public interface IWoltersKluwerCollectionsDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the wolters kluwer collections details.
        /// </summary>
        /// <param name="woltersKluwerCollectionsReportRequest">The wolters kluwer collections report request.</param>
        /// <returns>
        /// Returns wolters kluwer collections report response
        /// </returns>
        WoltersKluwerCollectionsReportResponse GetWoltersKluwerCollectionsDetails(WoltersKluwerCollectionsReportRequest woltersKluwerCollectionsReportRequest);

        #endregion
    }
}
