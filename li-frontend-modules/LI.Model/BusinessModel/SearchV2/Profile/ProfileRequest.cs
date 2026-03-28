using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2.Profile
{
    /// <summary>
    /// Profile request class
    /// </summary>
    public class ProfileRequest
    {
        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileRequest"/> class.
        /// </summary>
        public ProfileRequest()
        {
            ExcludedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        #endregion
    }
}
