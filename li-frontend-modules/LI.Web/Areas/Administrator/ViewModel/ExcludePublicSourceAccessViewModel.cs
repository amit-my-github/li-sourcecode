using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Exclude public source access view model class.
    /// </summary>
    public class ExcludePublicSourceAccessViewModel
    {
        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the exclude public source access detail view models.
        /// </summary>
        /// <value>
        /// The exclude public source access detail view models.
        /// </value>
        public ICollection<ExcludePublicSourcesAccessDetailViewModel> ExcludePublicSourceAccessDetailViewModels { get; set; }
    }
}