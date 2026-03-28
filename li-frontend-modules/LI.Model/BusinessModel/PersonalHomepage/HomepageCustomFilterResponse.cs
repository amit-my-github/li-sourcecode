using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// HomePage Dossier response class
    /// </summary>
    public class HomepageCustomFilterResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageCustomFilterResponse"/> class.
        /// </summary>
        public HomepageCustomFilterResponse()
        {
            PinnedCustomFilters = new List<HomepageCustomFilterItem>();
            UnpinnedCustomFilters = new List<HomepageCustomFilterItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the pinned custom filters.
        /// </summary>
        /// <value>
        /// The pinned custom filters.
        /// </value>
        public ICollection<HomepageCustomFilterItem> PinnedCustomFilters { get; private set; }

        /// <summary>
        /// Gets the unpinned custom filters.
        /// </summary>
        /// <value>
        /// The unpinned custom filters.
        /// </value>
        public ICollection<HomepageCustomFilterItem> UnpinnedCustomFilters { get; private set; }

        #endregion
    }
}
