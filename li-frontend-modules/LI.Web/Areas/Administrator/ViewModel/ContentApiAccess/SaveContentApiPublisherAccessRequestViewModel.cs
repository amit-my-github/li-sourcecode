using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel.ContentApiAccess
{
    /// <summary>
    /// Save Content Api Publisher Access Request ViewModel Class.
    /// </summary>
    public class SaveContentApiPublisherAccessRequestViewModel
    {

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <value>
        /// The publishers.
        /// </value>
        public ICollection<string> Publishers { get; set; }

    }
}