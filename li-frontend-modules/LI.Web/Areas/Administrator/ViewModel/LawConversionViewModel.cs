using LI.Web.ViewModel;
using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Law conversion view model class
    /// </summary>
    public class LawConversionViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawConversionViewModel"/> class.
        /// </summary>
        public LawConversionViewModel()
        {
            LawConversions = new List<LawConversionDetailViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the law conversions.
        /// </summary>
        /// <value>
        /// The law conversions.
        /// </value>
        public ICollection<LawConversionDetailViewModel> LawConversions { get; private set; }

        /// <summary>
        /// Gets or sets the total count.
        /// </summary>
        /// <value>
        /// The total count.
        /// </value>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        #endregion
    }
}