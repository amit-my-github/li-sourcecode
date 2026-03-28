using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Custom filter profile class
    /// </summary>
    public class CustomFilterProfile
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterProfile"/> class.
        /// </summary>
        public CustomFilterProfile()
        {
            TextFilterData = new List<TextFilter>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }
        
        /// <summary>
        /// Gets or sets the text filter data.
        /// </summary>
        /// <value>
        /// The text filter data.
        /// </value>
        public ICollection<TextFilter> TextFilterData { get; private set; }

        /// <summary>
        /// Gets or sets the profile data from new search.
        /// </summary>
        /// <value>
        /// The profile data from new search.
        /// </value>
        public string ProfileDataFromNewSearch { get; set; }

        #endregion
    }
}
