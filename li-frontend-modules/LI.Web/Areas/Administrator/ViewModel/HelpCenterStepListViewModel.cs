using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Help center step ListView model class
    /// </summary>
    public class HelpCenterStepListViewModel
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterStepListViewModel"/> class.
        /// </summary>
        public HelpCenterStepListViewModel()
        {
            Steps = new List<HelpCenterStepDetailViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        public ICollection<HelpCenterStepDetailViewModel> Steps { get; private set; }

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