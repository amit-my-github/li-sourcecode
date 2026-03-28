using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document special features class.
    /// </summary>
    public class DocumentSpecialFeature
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSpecialFeature"/> class.
        /// </summary>
        public DocumentSpecialFeature()
        {
            SpecialFeatures = new List<SpecialFeatureLink>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets the special features.
        /// </summary>
        /// <value>
        /// The special features.
        /// </value>
        public ICollection<SpecialFeatureLink> SpecialFeatures { get; }

        #endregion

    }
}
