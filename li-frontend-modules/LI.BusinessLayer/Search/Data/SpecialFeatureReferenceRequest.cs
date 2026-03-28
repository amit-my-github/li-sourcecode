using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Data
{
    /// <summary>
    /// Special feature reference request
    /// </summary>
    public class SpecialFeatureReferenceRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureReferenceRequest"/> class.
        /// </summary>
        public SpecialFeatureReferenceRequest()
        {
            SpecialFeatureDocumentReference = new List<SpecialFeatureRequest>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the special feature name.
        /// </summary>
        /// <value>
        /// The type of the special feature name.
        /// </value>
        public string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the key parameter.
        /// </summary>
        /// <value>
        /// The key parameter.
        /// </value>
        public string KeyParameter { get; set; }

        /// <summary>
        /// Gets or sets the special feature document reference.
        /// </summary>
        /// <value>
        /// The special feature document reference.
        /// </value>
        public ICollection<SpecialFeatureRequest> SpecialFeatureDocumentReference { get; }

        #endregion
    }
}
