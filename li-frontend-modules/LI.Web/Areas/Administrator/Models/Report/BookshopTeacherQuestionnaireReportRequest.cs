using LI.Model.BusinessModel.Reports;
using System;

namespace LI.Web.Areas.Administrator.Models.Report
{
    /// <summary>
    /// Bookshop teacher questionnaire report request class
    /// </summary>
    public class BookshopTeacherQuestionnaireReportRequest : IScheduleCriteriaData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>
        /// The start date.
        /// </value>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>
        /// The end date.
        /// </value>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the size of the page.
        /// </summary>
        /// <value>
        /// The size of the page.
        /// </value>
        public int PageSize { get; set; }

        #endregion
    }
}