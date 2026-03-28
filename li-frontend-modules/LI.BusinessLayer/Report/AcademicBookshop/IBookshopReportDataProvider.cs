using LI.Model.BusinessModel.Reports.AcademicBookshop;

namespace LI.BusinessLayer.Report.AcademicBookshop
{
    /// <summary>
    /// Interface for the bookshop report data provider.
    /// </summary>
    public interface IBookshopReportDataProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the teacher questionnaire report data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns bookshop questionnaire report data
        /// </returns>
        BookshopQuestionnaireReportData GetTeacherQuestionnaireReportData(BookshopTeacherQuestionnaireReportRequest request);

        #endregion
    }
}
