using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SpecialFeature
{
    /// <summary>
    /// Special feature option request class.
    /// </summary>
    public class SpecialFeatureOptionRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SpecialFeatureOptionRequest"/> class.
        /// </summary>
        public SpecialFeatureOptionRequest()
        {
            DocumentIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document ids.
        /// </summary>
        /// <value>
        /// The document ids.
        /// </value>
        public ICollection<string> DocumentIds{ get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to show only searchable special feature.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show only searchable special feature; otherwise, <c>false</c>.
        /// </value>
        public bool ShowOnlySearchableSpecialFeature { get; set; }

        #endregion
    }
}
