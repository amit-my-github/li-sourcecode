using System;

namespace LI.Web.Areas.Administrator.ViewModel
{
    /// <summary>
    /// Company access code view model class
    /// </summary>
    [Serializable]
    public class CompanyAccessCodeViewModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has access to all.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is assign to all user or not.
        /// </value>
        public bool HasAccessToAll { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is excluded.
        /// </summary>
        /// <value>
        /// true instance indicate that whether access code is exclude for a particular user or not.
        /// </value>
        public bool IsExcluded { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int SubSiteId { get; set; }

        /// <summary>
        /// Gets or sets the name of the publication title.
        /// </summary>
        /// <value>
        /// The name of the publication title.
        /// </value>
        public string PublicationTitleName { get; set; }

        /// <summary>
        /// Gets or sets the name of the publisher.
        /// </summary>
        /// <value>
        /// The name of the publisher.
        /// </value>
        public string PublisherName { get; set; }
    }
}