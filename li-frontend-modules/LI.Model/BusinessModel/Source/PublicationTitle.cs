using System.Collections.Generic;

namespace LI.Model.BusinessModel.Source
{
    /// <summary>
    /// Publication title class.
    /// </summary>
    public class PublicationTitle
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the sub sites.
        /// </summary>
        /// <value>
        /// The sub sites.
        /// </value>
        public ICollection<SubSiteMapper> SubSites { get; set; }

        /// <summary>
        /// Gets or sets the languages.
        /// </summary>
        /// <value>
        /// The languages.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<LanguageMapping> Languages { get; set; }

    }
}
