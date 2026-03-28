using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness list response class
    /// </summary>
    public class AwarenessListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessListResponse"/> class.
        /// </summary>
        public AwarenessListResponse()
        {
            AwarenessItems = new List<AwarenessItem>();
            Navigation = new List<AwarenessNavigationGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        /// <value>
        /// The count.
        /// </value>
        public int Count { get; set; }

        /// <summary>
        /// Gets or sets the awareness items.
        /// </summary>
        /// <value>
        /// The awareness items.
        /// </value>
        public ICollection<AwarenessItem> AwarenessItems { get; private set; }

        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<AwarenessNavigationGroup> Navigation { get; private set; }

        #endregion
    }
}
