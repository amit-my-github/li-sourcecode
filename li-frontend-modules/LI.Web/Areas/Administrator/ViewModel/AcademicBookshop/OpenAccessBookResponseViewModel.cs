using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.AcademicBookshop
{
    /// <summary>
    /// Open access book response view model class
    /// </summary>
    public class OpenAccessBookResponseViewModel
    {
        /// <summary>
        /// Gets or sets the open access books.
        /// </summary>
        /// <value>
        /// The open access books.
        /// </value>
        public ICollection<OpenAccessBookViewModel> OpenAccessBooks { get; set; }

        /// <summary>
        /// Gets or sets the total result.
        /// </summary>
        /// <value>
        /// The total result.
        /// </value>
        public int TotalResult { get; set; }
    }
}