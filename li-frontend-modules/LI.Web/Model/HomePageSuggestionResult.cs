using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.Web.Model
{
    /// <summary>
    /// Homepage suggestion result class
    /// </summary>
    public class HomepageSuggestionResult
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is success.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is success; otherwise, <c>false</c>.
        /// </value>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Gets or sets the suggestions.
        /// </summary>
        /// <value>
        /// The suggestions.
        /// </value>
        public ICollection<HomepageSuggestion> Suggestions { get; set; }

        #endregion
    }
}