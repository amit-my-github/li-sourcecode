using LI.Model.BusinessModel.Reports;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// User Visit Report Export Interface.
    /// </summary>
    public interface IUserVisitReportExport : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Exports the specified user visit report request.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        byte[] Export(UserVisitReportRequest userVisitReportRequest);

        #endregion
    }
}
