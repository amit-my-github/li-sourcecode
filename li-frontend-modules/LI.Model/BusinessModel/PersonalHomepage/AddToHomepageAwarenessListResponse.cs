using System.Collections.Generic;
using LI.Model.BusinessModel.Search;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Homepage awareness list response class for lightbox
    /// </summary>
    public class AddToHomepageAwarenessListResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddToHomepageAwarenessListResponse"/> class.
        /// </summary>
        public AddToHomepageAwarenessListResponse()
        {
            AlertInfo = new Dictionary<string, ICollection<string>>();
            AdvancePreSelectionFilters = new List<CustomFilterPreviewMetadata>();
            MainFilters = new List<string>();
        }

        #endregion

        #region Properties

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
        /// Gets or sets the type of the awareness.
        /// </summary>
        /// <value>
        /// The type of the awareness.
        /// </value>
        public string AwarenessType { get; set; }

        /// <summary>
        /// Gets or sets the advance preselection filters.
        /// </summary>
        /// <value>
        /// The advance preselection filters.
        /// </value>
        public ICollection<CustomFilterPreviewMetadata> AdvancePreSelectionFilters { get; private set; }

        /// <summary>
        /// Gets or sets the main filters.
        /// </summary>
        /// <value>
        /// The main filters.
        /// </value>
        public ICollection<string> MainFilters { get; private set; }

        /// <summary>
        /// Gets or sets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public IDictionary<string, ICollection<string>> AlertInfo { get; private set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        #endregion
    }
}
