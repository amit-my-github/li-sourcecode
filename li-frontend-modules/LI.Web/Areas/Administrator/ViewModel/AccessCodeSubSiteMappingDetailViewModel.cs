using System.Collections.Generic;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Access code sub site mapping detail view model class
    /// </summary>
    public class AccessCodeSubSiteMappingDetailViewModel
    {
        /// <summary>
        /// Gets or sets the publisher identifier.
        /// </summary>
        /// <value>
        /// The publisher identifier.
        /// </value>
        public int? PublisherId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }

        /// <summary>
        /// Gets or sets the access code detail view models.
        /// </summary>
        /// <value>
        /// The access code detail view models.
        /// </value>
        public ICollection<AccessCodeDetailViewModel> AccessCodeDetailViewModels { get; set; }
    }
}