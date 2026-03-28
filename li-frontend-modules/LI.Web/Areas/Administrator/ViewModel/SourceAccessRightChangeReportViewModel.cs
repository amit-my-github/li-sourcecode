using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Source access right change report view model class
    /// </summary>
    public class SourceAccessRightChangeReportViewModel
    {
        #region  Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceAccessRightChangeReportViewModel"/> class.
        /// </summary>
        public SourceAccessRightChangeReportViewModel()
        {
            SourceAccessRightsChangeReportData = new List<SourceAccessRightChangeViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the source access rights change report data.
        /// </summary>
        /// <value>
        /// The source access rights change report data.
        /// </value>
        public ICollection<SourceAccessRightChangeViewModel> SourceAccessRightsChangeReportData { get; private set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }

        #endregion
    }
}