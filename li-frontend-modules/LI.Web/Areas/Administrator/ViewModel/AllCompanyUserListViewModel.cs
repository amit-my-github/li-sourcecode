using LI.Web.ViewModel;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// All company user list view model class.
    /// </summary>
    public class AllCompanyUserListViewModel
    {

        /// <summary>
        /// Gets or sets the name of the filter.
        /// </summary>
        /// <value>
        /// The name of the filter.
        /// </value>
        public string FilterName { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the company statistics counts view model.
        /// </summary>
        /// <value>
        /// The company statistics counts view model.
        /// </value>
        public CompanyStatisticsCountsViewModel CompanyStatisticsCountsViewModel { get; set; }

        /// <summary>
        /// Gets or Sets the Message of Light Box.
        /// </summary>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }
    }
}