using System.Collections.Generic;

namespace LI.Model.BusinessModel.Reports.AcademicBookshop
{
    /// <summary>
    /// Bookshop questionnaire report data class
    /// </summary>
    public class BookshopQuestionnaireReportData
    {
        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="BookshopQuestionnaireReportData"/> class.
        /// </summary>
        public BookshopQuestionnaireReportData()
        {
            BookshopTeacherQuestionnaireDetails = new List<BookshopTeacherQuestionnaireDetails>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the bookshop teacher questionnaire details.
        /// </summary>
        /// <value>
        /// The bookshop teacher questionnaire details.
        /// </value>
        public ICollection<BookshopTeacherQuestionnaireDetails> BookshopTeacherQuestionnaireDetails { get; private set; }

        /// <summary>
        /// Gets or sets the total rows.
        /// </summary>
        /// <value>
        /// The total rows.
        /// </value>
        public int TotalRows { get; set; }

        #endregion
    }
}
