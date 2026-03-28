using System.Collections.Generic;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Awareness navigation group class
    /// </summary>
    public class AwarenessNavigationGroup
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessNavigationGroup"/> class.
        /// </summary>
        public AwarenessNavigationGroup()
        {
            AwarenessNavigationItems = new List<AwarenessNavigationItem>();
        }

        #endregion

        #region Properties


        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the awareness navigation items.
        /// </summary>
        /// <value>
        /// The awareness navigation items.
        /// </value>
        public ICollection<AwarenessNavigationItem> AwarenessNavigationItems { get; private set; }

        #endregion

    }
}
