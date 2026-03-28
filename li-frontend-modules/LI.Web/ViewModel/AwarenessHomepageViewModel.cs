using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Awareness homepage view model class
    /// </summary>
    public class AwarenessHomepageViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessHomepageViewModel"/> class.
        /// </summary>
        public AwarenessHomepageViewModel()
        {
            PinnedAwareness = new List<HomepageAwarenessDetailViewModel>();
            UnpinnedAwareness = new List<HomepageAwarenessDetailViewModel>();
        }

        #endregion
        
        #region Properties

        /// <summary>
        /// Gets the pinned awareness.
        /// </summary>
        /// <value>
        /// The pinned awareness.
        /// </value>
        public ICollection<HomepageAwarenessDetailViewModel> PinnedAwareness { get; private set; }

        /// <summary>
        /// Gets the unpinned awareness.
        /// </summary>
        /// <value>
        /// The unpinned awareness.
        /// </value>
        public ICollection<HomepageAwarenessDetailViewModel> UnpinnedAwareness { get; private set; }

        #endregion
    }
}