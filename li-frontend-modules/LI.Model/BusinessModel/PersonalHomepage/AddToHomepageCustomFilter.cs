using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// Add to homepage custom filter class
    /// </summary>
    public class AddToHomepageCustomFilter
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddToHomepageCustomFilter"/> class.
        /// </summary>
        public AddToHomepageCustomFilter()
        {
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

        #endregion
    }
}
