using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Alternative publication response class
    /// </summary>
    public class AlternativePublicationResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the alternative publications.
        /// </summary>
        /// <value>
        /// The alternative publications.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public ICollection<AlternativePublication> AlternativePublications { get; set; }

        #endregion
    }
}
