using System.Collections.Generic;
using LI.Model.BusinessModel.User;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Release book user lock view model class
    /// </summary>
    public class ReleaseBookUserLockViewModel
    {
        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the source identifier.
        /// </summary>
        /// <value>
        /// The source identifier.
        /// </value>
        public int? SourceId { get; set; }

        /// <summary>
        /// Gets or sets the application users.
        /// </summary>
        /// <value>
        /// The application users.
        /// </value>
        public ICollection<AppUser> AppUsers { get; set; }
    }
}