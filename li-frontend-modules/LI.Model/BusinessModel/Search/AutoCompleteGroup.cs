using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Auto complete group class
    /// </summary>
    public class AutoCompleteGroup
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoCompleteGroup"/> class.
        /// </summary>
        public AutoCompleteGroup()
        {
            AutoCompleteSuggestions = new List<AutoCompleteSuggestion>();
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
        /// Gets or sets the auto complete suggestions.
        /// </summary>
        /// <value>
        /// The auto complete suggestions.
        /// </value>
        public ICollection<AutoCompleteSuggestion> AutoCompleteSuggestions { get; private set; }

        #endregion
    }
}
