using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.ContentApiAccess
{
    /// <summary>
    /// Save Content Api IpAddress Access Request View Model Class
    /// </summary>
    public class SaveContentApiIpAddressAccessRequestViewModel
    {
        /// <summary>
        /// Gets or sets the book licenses.
        /// </summary>
        /// <value>
        /// The books licenses.
        /// </value>
        public ICollection<string> IpAddress { get; set; }

    }
}