using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage source list response class
    /// </summary>
    public class HomepageSourceListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageSourceListResponse"/> class.
        /// </summary>
        public HomepageSourceListResponse()
        {
            PinnedSources = new List<HomepageSourceResponse>();
            UnpinnedSources = new List<HomepageSourceResponse>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the pinned sources.
        /// </summary>
        /// <value>
        /// The pinned sources.
        /// </value>
        public ICollection<HomepageSourceResponse> PinnedSources { get; private set; }

        /// <summary>
        /// Gets the unpinned sources.
        /// </summary>
        /// <value>
        /// The unpinned sources.
        /// </value>
        public ICollection<HomepageSourceResponse> UnpinnedSources { get; private set; }

        #endregion
    }
}
